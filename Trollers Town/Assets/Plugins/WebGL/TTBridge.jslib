mergeInto(LibraryManager.library, {
  // Solo durante el control del personaje en Historia. El navegador puede
  // entregar dos pulsaciones entre frames. Conservar sus tiempos y orden.
  TTStoryTouches: function(enabled, output) {
    var state=Module.ttStoryTouch;
    if (!enabled) {
      if (state) state.stop();
      return 0;
    }
    if (!state) {
      var canvas=Module.canvas;
      var points=new Map(), types=['touchstart','touchmove','touchend','touchcancel'];
      var clear=function(){ points.clear(); };
      var receive=function(e) {
        if (e.target!==canvas) return;
        if (e.cancelable) e.preventDefault();
        e.stopImmediatePropagation();
        var rect=canvas.getBoundingClientRect();
        if (!rect.width || !rect.height) { clear(); return; }
        for (var i=0;i<e.changedTouches.length;i++) {
          var t=e.changedTouches[i], id=t.identifier;
          var point=points.get(id);
          if (!point) {
            if (e.type!=='touchstart' || points.size>=10) continue;
            point={queue:[],last:null};
            points.set(id,point);
          }
          var phase=e.type==='touchstart'?1:e.type==='touchmove'?2:e.type==='touchend'?3:4;
          var q=point.queue;
          if (phase===2 && q.length && q[q.length-1].phase===2) q.pop();
          if (q.length>=12) { clear(); return; }
          q.push({phase:phase,x:(t.clientX-rect.left)/rect.width,
            y:1-(t.clientY-rect.top)/rect.height,time:e.timeStamp*.001});
        }
      };
      types.forEach(function(name){window.addEventListener(name,receive,{capture:true,passive:false});});
      window.addEventListener('blur',clear);
      document.addEventListener('visibilitychange',clear);
      state=Module.ttStoryTouch={points:points,stop:function(){
        types.forEach(function(name){window.removeEventListener(name,receive,true);});
        window.removeEventListener('blur',clear);
        document.removeEventListener('visibilitychange',clear);
        Module.ttStoryTouch=null;
      }};
    }
    var at=output>>2,count=0;
    state.points.forEach(function(point,id) {
      var next=point.queue.shift() || point.last;
      HEAPF32[at++]=id;
      HEAPF32[at++]=next.phase;
      HEAPF32[at++]=next.x;
      HEAPF32[at++]=next.y;
      HEAPF32[at++]=next.time;
      count++;
      if (next.phase>=3 && !point.queue.length) state.points.delete(id);
      else { point.last=next; next.phase=2; }
    });
    return count;
  },
  TTSetInvite: function(link) {
    if (typeof window['ttSetInvite'] === 'function') window['ttSetInvite'](UTF8ToString(link));
  },
  TTCopyInvite: function(link) {
    var url = UTF8ToString(link);
    if (typeof window['ttCopyInvite'] === 'function') {
      window['ttCopyInvite'](url);
    } else {
      // The unwrapped Unity development player has no site controls.
      window.prompt("Copia el enlace de invitación", url);
    }
  },
  TTStart: function(url) {
    var stream = {messages: [], socket: null, failed:false};
    Module.ttRoom = stream;
    try {
      var ws = stream.socket = new WebSocket(UTF8ToString(url));
      ws.onmessage = function(e) {
        if (typeof e.data !== 'string' || e.data.length > 96000 || stream.messages.length > 96) {
          stream.failed=true; ws.close(); return;
        }
        stream.messages.push(e.data);
      };
      ws.onclose = ws.onerror = function() {stream.failed=true;};
    } catch (e) {stream.failed=true;}
  },
  TTStatus: function() {
    var s=Module.ttRoom;
    return !s || s.failed || !s.socket ? 3 : s.socket.readyState;
  },
  TTPop: function(buffer,len) {
    var s=Module.ttRoom;
    if (!s || s.messages.length===0) return 0;
    var message=s.messages.shift();
    return stringToUTF8(message,buffer,len);
  },
  TTWrite: function(packet) {
    var s=Module.ttRoom;
    if(s && s.socket && s.socket.readyState===1 && s.socket.bufferedAmount < 16384)
      s.socket.send(UTF8ToString(packet));
  },
  TTClose: function() {
    var s=Module.ttRoom;
    if (s && s.socket) s.socket.close(1000);
    Module.ttRoom=null;
  }
});
