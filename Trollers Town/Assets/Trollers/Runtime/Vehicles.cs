using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TT
{
    /// <summary>
    /// Deterministic runtime vehicle fleet. The old baked parking meshes are
    /// replaced by interactive vehicles using the same map registry.
    /// </summary>
    public sealed class VehicleWorld : IDisposable
    {
        readonly Friday owner;
        readonly Transform root;
        readonly List<VehicleController> fleet = new List<VehicleController>();
        VehicleController current;
        bool audioEnabled = true;

        public bool IsDriving => current != null && current.IsOccupied;
        public VehicleController Current => current;
        public string Station => current == null ? "" : current.Station;
        public float Speed => current == null ? 0 : current.Speed;

        public VehicleWorld(Friday owner, Transform parent)
        {
            this.owner = owner;
            root = Studio.Group(parent, "Vehículos · flota conducible");
            int index = 0;
            foreach (var piece in LesHortes.Equipamiento())
            {
                if (piece.tipo != LesHortes.Uso.Coche) continue;
                var p = piece.pie;
                p.y = Town.Ground(p) + .58f;
                fleet.Add(VehicleController.Create(root, p, piece.giro, piece.color, index++));
            }
            Physics.SyncTransforms();
        }

        public void Toggle()
        {
            if (IsDriving) Exit(); else EnterNearest();
        }

        void EnterNearest()
        {
            if (owner.Player == null) return;
            VehicleController best = null;
            float range = 5.2f * 5.2f;
            foreach (var vehicle in fleet)
            {
                if (vehicle.IsOccupied) continue;
                float d = (vehicle.transform.position - owner.Player.position).sqrMagnitude;
                if (d < range) { range = d; best = vehicle; }
            }
            if (best == null)
            {
                owner.VehicleMessage("Acércate a un vehículo y pulsa G para conducir");
                return;
            }
            current = best;
            best.SetOccupied(true);
            owner.MountVehicle(best);
            owner.VehicleMessage("Vehículo listo · W/S acelera · A/D gira · Espacio frena · G baja · R radio");
        }

        void Exit()
        {
            if (current == null) return;
            var leaving = current;
            current = null;
            leaving.SetOccupied(false);
            owner.UnmountVehicle(leaving);
            owner.VehicleMessage("Has bajado del vehículo");
        }

        public void Tick(float dt, float throttle, float steer, bool brake)
        {
            if (!IsDriving) return;
            current.Drive(dt, throttle, steer, brake);
            owner.SyncVehicle(current, dt);
        }

        public void Cull(Vector3 viewer)
        {
            foreach (var vehicle in fleet)
                vehicle.SetVisible(vehicle.IsOccupied || (vehicle.transform.position - viewer).sqrMagnitude < 190f * 190f);
        }

        public void NextStation()
        {
            if (!IsDriving) return;
            current.NextStation();
            owner.VehicleMessage(current.Station + " · emisora en castellano");
        }

        public void SetAudioEnabled(bool enabled)
        {
            if (audioEnabled == enabled) return;
            audioEnabled = enabled;
            foreach (var vehicle in fleet) vehicle.SetRadioEnabled(enabled && vehicle.IsOccupied);
        }

        public void Dispose()
        {
            foreach (var vehicle in fleet) if (vehicle) UnityEngine.Object.Destroy(vehicle.gameObject);
            fleet.Clear(); current = null;
            VehicleRadio.Release();
            if (root) UnityEngine.Object.Destroy(root.gameObject);
        }
    }

    public sealed class VehicleController : MonoBehaviour
    {
        static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        static readonly Color[] paints = {
            new Color(.78f,.08f,.055f), new Color(.06f,.28f,.58f), new Color(.08f,.48f,.33f),
            new Color(.78f,.52f,.08f), new Color(.33f,.34f,.39f), new Color(.70f,.14f,.38f)
        };
        readonly List<Transform> wheels = new List<Transform>();
        readonly List<Light> lamps = new List<Light>();
        Transform driverSeat, passengerLeft, passengerRight;
        Figure passengerA, passengerB;
        AudioSource radio;
        int station;
        float speed;
        bool occupied;
        int vehicleIndex;
        Vector3 safePosition;
        Renderer[] renderers = Array.Empty<Renderer>();
        bool visible = true;
        bool radioEnabled = true;

        public bool IsOccupied => occupied;
        public float Speed => speed;
        public string Station => VehicleRadio.Names[station];
        public Transform DriverSeat => driverSeat;

        public static VehicleController Create(Transform parent, Vector3 position, Quaternion rotation, int color, int index)
        {
            var go = new GameObject("Vehículo " + (index + 1).ToString("00"));
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, rotation);
            var vehicle = go.AddComponent<VehicleController>();
            vehicle.Build(color, index);
            return vehicle;
        }

        void Build(int colorIndex, int index)
        {
            vehicleIndex = index;
            safePosition = transform.position;
            var paint = paints[Mathf.Abs(colorIndex + index) % paints.Length];
            var body = Material("car:" + Mathf.Abs(colorIndex + index) % paints.Length, paint, .86f, .8f);
            var dark = Material("rubber", new Color(.018f,.021f,.028f), .1f, .52f);
            var glass = Material("glass", new Color(.055f,.14f,.19f), .18f, .93f, true);
            var chrome = Material("chrome", new Color(.48f,.53f,.56f), .95f, .92f);
            var head = Material("headlamp", new Color(1f,.77f,.35f), .28f, .74f, false, new Color(1f,.39f,.08f)*2.1f);
            var rear = Material("rear-lamp", new Color(.55f,.015f,.01f), .26f, .72f, false, new Color(1f,.015f,.005f)*1.6f);

            Part(PrimitiveType.Cube, "Chasis", new Vector3(0,.42f,0), new Vector3(4.22f,.52f,1.82f), body);
            Part(PrimitiveType.Cube, "Capó", new Vector3(0,.71f,.72f), new Vector3(3.35f,.2f,.69f), body);
            Part(PrimitiveType.Cube, "Techo", new Vector3(0,1.05f,-.08f), new Vector3(2.42f,.22f,1.02f), body);
            Part(PrimitiveType.Cube, "Cristal delantero", new Vector3(0,1.08f,.48f), new Vector3(2.19f,.05f,.43f), glass, Quaternion.Euler(-14,0,0));
            Part(PrimitiveType.Cube, "Cristal trasero", new Vector3(0,1.08f,-.55f), new Vector3(2.19f,.05f,.34f), glass, Quaternion.Euler(14,0,0));
            Part(PrimitiveType.Cube, "Parachoques delantero", new Vector3(0,.38f,1.02f), new Vector3(4.16f,.16f,.12f), chrome);
            Part(PrimitiveType.Cube, "Parachoques trasero", new Vector3(0,.38f,-1.02f), new Vector3(4.16f,.16f,.12f), chrome);
            for (int side = -1; side <= 1; side += 2)
            {
                Part(PrimitiveType.Cube, "Lateral", new Vector3(side*2.08f,.57f,0), new Vector3(.10f,.22f,1.52f), chrome);
                Part(PrimitiveType.Cube, "Espejo", new Vector3(side*1.36f,1.02f,.55f), new Vector3(.12f,.10f,.22f), chrome);
                for (int z = -1; z <= 1; z += 2)
                {
                    var wheel = Part(PrimitiveType.Cylinder, "Rueda", new Vector3(side*1.48f,.34f,z*.67f), new Vector3(.34f,.18f,.34f), dark, Quaternion.Euler(0,0,90));
                    wheels.Add(wheel);
                    Part(PrimitiveType.Cylinder, "Llanta", new Vector3(side*1.49f,.34f,z*.67f), new Vector3(.17f,.20f,.17f), chrome, Quaternion.Euler(0,0,90));
                }
            }
            for (int side = -1; side <= 1; side += 2)
            {
                Part(PrimitiveType.Cube, "Faro", new Vector3(side*.78f,.64f,1.07f), new Vector3(.53f,.18f,.045f), head);
                Part(PrimitiveType.Cube, "Piloto", new Vector3(side*.78f,.64f,-1.07f), new Vector3(.53f,.18f,.045f), rear);
                var light = new GameObject("Luz de carretera").AddComponent<Light>();
                light.transform.SetParent(transform, false); light.transform.localPosition = new Vector3(side*.78f,.64f,1.09f);
                light.transform.localRotation = Quaternion.Euler(8, side*8, 0); light.type = LightType.Spot;
                light.range = 12; light.spotAngle = 38; light.innerSpotAngle = 22; light.intensity = 1.8f;
                light.color = new Color(1f,.8f,.55f); light.enabled = false; lamps.Add(light);
            }

            driverSeat = Seat("Asiento conductor", new Vector3(-.48f,.62f,.04f));
            passengerLeft = Seat("Asiento acompañante izquierdo", new Vector3(.48f,.62f,.04f));
            passengerRight = Seat("Asiento trasero", new Vector3(.48f,.62f,-.58f));
            var collider = gameObject.AddComponent<BoxCollider>(); collider.center = new Vector3(0,.59f,0); collider.size = new Vector3(4.25f,1.12f,1.86f);
            var rb = gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            radio = gameObject.AddComponent<AudioSource>(); radio.clip = VehicleRadio.Clip(station); radio.loop = true;
            radio.playOnAwake = false; radio.spatialBlend = .08f; radio.volume = .24f; radio.dopplerLevel = 0;
            renderers = GetComponentsInChildren<Renderer>(true);
        }

        Transform Seat(string name, Vector3 p)
        {
            var go = new GameObject(name); go.transform.SetParent(transform, false); go.transform.localPosition = p; return go.transform;
        }

        Transform Part(PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material, Quaternion rotation = default)
        {
            var go = GameObject.CreatePrimitive(type); go.name = name; go.transform.SetParent(transform, false);
            go.transform.localPosition = position; go.transform.localRotation = rotation == default ? Quaternion.identity : rotation;
            go.transform.localScale = scale; go.GetComponent<Renderer>().sharedMaterial = material;
            var c = go.GetComponent<Collider>(); if (c) Destroy(c);
            var renderer = go.GetComponent<Renderer>(); renderer.shadowCastingMode = ShadowCastingMode.On; renderer.receiveShadows = true;
            return go.transform;
        }

        static Material Material(string key, Color color, float metallic, float smooth, bool transparent = false, Color emission = default)
        {
            if (materials.TryGetValue(key, out var cached) && cached) return cached;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader) {name = "Vehículo · " + key}; material.color = color;
            material.SetFloat("_Metallic", metallic); material.SetFloat("_Smoothness", smooth);
            if (transparent)
            {
                material.SetFloat("_Surface", 1); material.SetFloat("_Blend", 0); material.SetFloat("_AlphaClip", 0);
                material.renderQueue = 3000; var c = material.color; c.a = .42f; material.color = c;
            }
            if (emission != default) { material.EnableKeyword("_EMISSION"); material.SetColor("_EmissionColor", emission); }
            materials[key] = material; return material;
        }

        public void SetOccupied(bool active)
        {
            occupied = active; foreach (var lamp in lamps) lamp.enabled = active;
            if (active && passengerA == null)
            {
                passengerA = new Figure(passengerLeft, (vehicleIndex + 2) % Cabinet.Count);
                passengerB = new Figure(passengerRight, (vehicleIndex + 4) % Cabinet.Count);
                passengerA.root.gameObject.layer = 10; passengerB.root.gameObject.layer = 10;
                renderers = GetComponentsInChildren<Renderer>(true);
            }
            if (passengerA != null) { passengerA.root.gameObject.SetActive(active); passengerB.root.gameObject.SetActive(active); }
            if (radio)
            {
                if (active) { radio.clip = VehicleRadio.Clip(station); radio.Play(); } else radio.Stop();
            }
        }

        public void SetRadioEnabled(bool enabled)
        {
            if (!radio) return;
            if (radioEnabled == enabled) return;
            radioEnabled = enabled;
            if (!enabled || !occupied) radio.Pause(); else if (!radio.isPlaying) radio.Play();
        }

        public void NextStation()
        {
            station = (station + 1) % VehicleRadio.Names.Length;
            if (radio) { radio.clip = VehicleRadio.Clip(station); radio.Play(); }
        }

        public void Drive(float dt, float throttle, float steer, bool brake)
        {
            throttle = Mathf.Clamp(throttle, -1, 1); steer = Mathf.Clamp(steer, -1, 1);
            float target = Mathf.Abs(throttle) < .02f ? 0 : throttle > 0 ? 18.5f : -7.5f;
            float acceleration = brake ? 25f : Mathf.Abs(target) < .1f ? 10f : 11f;
            speed = Mathf.MoveTowards(speed, target, acceleration * dt);
            float grip = Mathf.Clamp01(Mathf.Abs(speed) / 2.7f);
            transform.Rotate(0, steer * 64f * grip * dt * (speed < 0 ? -1 : 1), 0, Space.Self);
            var next = transform.position + transform.forward * speed * dt;
            var direction = next - transform.position; direction.y = 0;
            if (direction.sqrMagnitude > .0001f && Physics.SphereCast(transform.position + Vector3.up*.62f, .57f, direction.normalized, out var hit, direction.magnitude + .33f, 257, QueryTriggerInteraction.Ignore) && !hit.collider.transform.IsChildOf(transform))
                speed = Mathf.MoveTowards(speed, 0, 34f * dt);
            next = transform.position + transform.forward * speed * dt;
            float floor = Town.Ground(next);
            if (floor > -410 && floor < next.y + 32) next.y = floor + .58f;
            else { speed = 0; next = safePosition; floor = Town.Ground(next); }
            float ahead = Town.Ground(next + transform.forward * .9f);
            float slope = floor > -410 && ahead > -410 ? Mathf.Clamp(Mathf.Atan2(ahead-floor,.9f)*Mathf.Rad2Deg,-12,12) : 0;
            transform.SetPositionAndRotation(next, Quaternion.Euler(slope, transform.eulerAngles.y, 0));
            safePosition = transform.position;
            foreach (var wheel in wheels) if (wheel) wheel.Rotate(Vector3.right, speed * dt * 48, Space.Self);
            if (passengerA != null) { passengerA.Animate(dt, 0, false, true); passengerB.Animate(dt, 0, false, true); }
        }

        public void RemotePose(Vector3 position, float yaw)
        {
            if (float.IsNaN(position.x) || float.IsNaN(position.y) || float.IsNaN(position.z)) return;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
            safePosition = position; speed = 0;
        }

        public void SetVisible(bool visible)
        {
            if (this.visible == visible) return;
            this.visible = visible;
            foreach (var renderer in renderers) if (renderer) renderer.enabled = visible;
            if (!occupied) foreach (var lamp in lamps) lamp.enabled = false;
        }

        public static void ReleaseMaterials()
        {
            foreach (var material in materials.Values) if (material) Destroy(material); materials.Clear();
        }
    }

    /// <summary>Original PCM loops. They are safe offline fallbacks for WebGL.</summary>
    static class VehicleRadio
    {
        public static readonly string[] Names = {"Radio Palla", "Ibi FM", "Noche Levante"};
        static readonly Dictionary<int, AudioClip> clips = new Dictionary<int, AudioClip>();
        const int Rate = 22050;

        public static AudioClip Clip(int station)
        {
            station = Mathf.Abs(station) % Names.Length;
            if (clips.TryGetValue(station, out var found) && found) return found;
            const int seconds = 12; var data = new float[Rate * seconds]; double phase = 0;
            int[] notes = station == 0 ? new[]{60,64,67,72} : station == 1 ? new[]{55,59,62,67} : new[]{52,57,60,64};
            for (int i = 0; i < data.Length; i++)
            {
                double t = i / (double)Rate; int bar = (int)(t * 2.0) % notes.Length;
                double hz = 440 * Math.Pow(2, (notes[bar] - 69) / 12.0); phase += hz / Rate;
                double pulse = Math.Sin(Math.PI * Math.Min(1, (t % .5) * 2));
                data[i] = (float)(Math.Sin(phase * Math.PI * 2) * .13 * pulse + Math.Sin(phase * Math.PI + station * .7) * .035 + (t < 1.2 ? Math.Sin(t * (station + 3) * Math.PI * 2) * (1.2 - t) * .09 : 0));
            }
            var clip = AudioClip.Create("Emisora · " + Names[station], data.Length, 1, Rate, false); clip.SetData(data, 0); clips[station] = clip; return clip;
        }

        public static void Release()
        {
            foreach (var clip in clips.Values) if (clip) UnityEngine.Object.Destroy(clip); clips.Clear(); VehicleController.ReleaseMaterials();
        }
    }

    public sealed partial class Friday
    {
        VehicleWorld vehicles;
        internal Transform Player => player;
        internal bool IsDriving => vehicles != null && vehicles.IsDriving;
        internal float VehicleSpeed => vehicles == null ? 0 : vehicles.Speed;
        internal void VehicleMessage(string message) => Say(message);

        internal void MountVehicle(VehicleController vehicle)
        {
            motor.enabled = false; player.position = vehicle.transform.position;
            player.rotation = Quaternion.Euler(0, vehicle.transform.eulerAngles.y, 0);
            avatar.root.SetParent(vehicle.DriverSeat, false); avatar.root.localPosition = Vector3.zero;
            avatar.root.localRotation = Quaternion.identity; avatar.root.gameObject.layer = 10;
            yaw = vehicle.transform.eulerAngles.y; pitch = 5;
        }

        internal void SyncVehicle(VehicleController vehicle, float dt)
        {
            player.SetPositionAndRotation(vehicle.transform.position, Quaternion.Euler(0, vehicle.transform.eulerAngles.y, 0));
            yaw = vehicle.transform.eulerAngles.y; avatar.Animate(dt, Mathf.Abs(vehicle.Speed), false, true, Vector3.zero, false, pitch);
        }

        internal void UnmountVehicle(VehicleController vehicle)
        {
            avatar.root.SetParent(player, false); avatar.root.localPosition = Vector3.zero; avatar.root.localRotation = Quaternion.identity;
            avatar.root.gameObject.layer = 0; motor.enabled = true;
            var exit = vehicle.transform.position + vehicle.transform.right * 2.25f; exit.y = Town.Ground(exit) + .12f;
            Warp(exit, vehicle.transform.eulerAngles.y); avatar.root.gameObject.SetActive(third);
        }

        internal void BuildVehicles()
        {
            vehicles?.Dispose(); vehicles = new VehicleWorld(this, run);
        }

        internal void VehicleHud()
        {
            if (!IsDriving) return;
            Box(476, 626, 328, 51, Alpha(Ink, .84f)); Box(476, 626, 5, 51, Mint);
            Text(492, 630, 295, 20, vehicles.Station.ToUpperInvariant() + "   ·   " + Mathf.RoundToInt(Mathf.Abs(vehicles.Speed) * 3.6f) + " KM/H", 14, Peach, true);
            Text(492, 652, 295, 18, "W/S conducir   A/D girar   G bajar   R emisora", 12, Mist, false);
        }
    }
}
