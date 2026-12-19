mergeInto(LibraryManager.library, {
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
