mergeInto(LibraryManager.library,{
 RoomLocked:function(){return document.pointerLockElement?1:0;},
 RoomPixels:function(most){window.roomPixels(most);},
 RoomAskName:function(old){window.roomAskName(UTF8ToString(old));}
});
