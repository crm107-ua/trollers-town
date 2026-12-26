using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static TT.Studio;

namespace TT
{
    // Un hecho observable. El futuro sistema de testigos decidirá si hay infracción.
    public readonly struct PublicUrination
    {
        public readonly string nightId;
        public readonly int actor;
        public readonly Vector3 position;
        public readonly float minutesSinceStart;

        public PublicUrination(Night night, Vector3 position)
        {
            nightId = night.id;
            actor = night.actor;
            this.position = position;
            minutesSinceStart = night.minutes;
        }
    }

    public sealed class BladderAction
    {
        public event Action<PublicUrination> OutsideToilet;
        public bool Active { get; private set; }
        float initial;
        public float Progress { get; private set; }

        // Hace falta una pulsación nueva tras vaciar, moverse o abrir un menú.
        public bool Tick(Night night, float dt, bool pressed, bool held, bool stationary,
                         bool atToilet, Vector3 position)
        {
            if (!held || !stationary || night.ended || night.bladder <= 0)
            {
                Stop();
                return false;
            }
            if (dt <= 0) return Active;
            bool starting = !Active;
            if (starting)
            {
                if (!pressed || night.bladder < 1) return false;
                initial = night.bladder;
                Active = true;
            }
            // Una vejiga llena tarda unos seis segundos. Soltar conserva lo ya vaciado.
            night.bladder = Mathf.Max(0, night.bladder - 17f * dt);
            Progress = Mathf.Clamp01(1 - night.bladder / initial);
            if (night.bladder == 0) Active = false;
            if (starting && !atToilet) OutsideToilet?.Invoke(new PublicUrination(night, position));
            return true;
        }

        public void Stop()
        {
            Active = false;
            Progress = 0;
        }
    }

    public sealed partial class Friday
    {
        public BladderAction Relief { get; } = new BladderAction();
        const string ReliefService = "Mear";
        LineRenderer stream;
        Transform[] splashes;

        bool TryRelief(float dt, bool moving)
        {
            bool pressed = Down(Key.M);
            if (!pressed && !Relief.Active) return false;
            bool stationary = !moving && motor.isGrounded;
            if (pressed && !stationary) Say("Párate para mear.");
            else if (pressed && n.bladder < 1) Say("La vejiga está vacía.");
            bool used = Relief.Tick(n, dt, pressed, Held(Key.M), stationary,
                                    pressed && Nearby(town.toilets), player.position);
            if (used) service = ReliefService;
            if (!Relief.Active)
            {
                StopRelief();
                if (used) Say("Vejiga vacía.");
                return used;
            }
            busy = true;
            serviceTime = Relief.Progress;
            prompt = "Meando   ·   Suelta para parar";
            DrawStream();
            return true;
        }

        void StopRelief()
        {
            Relief.Stop();
            if (stream) stream.gameObject.SetActive(false);
            audioKit?.WaterImpact(false, false);
            if (service != ReliefService) return;
            busy = false;
            service = prompt = "";
            serviceTime = 0;
        }

        void DrawStream()
        {
            if (!stream)
            {
                stream = Group(run, "Chorro").gameObject.AddComponent<LineRenderer>();
                stream.sharedMaterial = Paint("E6CA68", true);
                stream.shadowCastingMode = ShadowCastingMode.Off;
                stream.receiveShadows = false;
                stream.useWorldSpace = true;
                stream.startWidth = .018f;
                stream.endWidth = .011f;
                splashes = new Transform[3];
                for (int i = 0; i < splashes.Length; ++i)
                    splashes[i] = Shape(stream.transform, "F1DB86", 0, 0, 0, .012f, .022f, .012f, glow:true);
            }
            stream.gameObject.SetActive(true);
            const int segments = 16;
            Vector3 start = player.position + Vector3.up * .86f + player.forward * .18f;
            // El origen está por debajo de los ojos. Compensar permite ver el arco al mirar al frente.
            float elevation = Mathf.Clamp(pitch * .70f - 13, -32, 53);
            // Con cámara al hombro, compensar su desplazamiento lateral hacia el punto de mira.
            float side = Vector3.Dot(cam.transform.position - start, player.right);
            float heading = Mathf.Atan2(side, 2.1f) * Mathf.Rad2Deg + n.Impairment * 13 * Mathf.Sin(effectClock*3);
            Vector3 velocity = player.rotation * Quaternion.Euler(elevation, heading, 0) * Vector3.forward * 4.4f;
            Vector3 previous = start;
            stream.positionCount = segments + 1;
            stream.SetPosition(0, start);
            bool contact = false;
            RaycastHit hit = default;
            for (int i = 1; i <= segments; ++i)
            {
                float t = i * .055f;
                Vector3 point = start + velocity * t + Physics.gravity * (.5f * t * t);
                // El controlador del jugador usa Ignore Raycast. Los disparadores no son superficies.
                if (Physics.Linecast(previous, point, out hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    contact = true;
                    stream.SetPosition(i, hit.point);
                    stream.positionCount = i + 1;
                    break;
                }
                stream.SetPosition(i, point);
                previous = point;
            }
            for (int i = 0; i < splashes.Length; ++i)
            {
                Transform drop = splashes[i];
                drop.gameObject.SetActive(contact);
                if (!contact) continue;
                float phase = Mathf.Repeat(Time.time * 6 + i / 3f, 1);
                Vector3 spread = Vector3.ProjectOnPlane(player.right * (i - 1) - player.forward * .4f, hit.normal);
                drop.position = hit.point + spread * (.13f * phase) + hit.normal * (.32f * phase * (1 - phase));
            }
            audioKit?.WaterImpact(contact, hit.normal.y < .55f);
        }
    }

    public sealed partial class Soundtrack
    {
        AudioSource impactWater;

        internal void WaterImpact(bool contact, bool wall)
        {
            if (!contact || fx.volume <= 0)
            {
                if (impactWater && impactWater.isPlaying) impactWater.Stop();
                return;
            }
            if (!impactWater) impactWater = Bus("water");
            impactWater.pitch = wall ? 1.15f : .84f;
            impactWater.volume = fx.volume * (wall ? .42f : .30f);
            if (!impactWater.isPlaying) impactWater.Play();
        }
    }
}
