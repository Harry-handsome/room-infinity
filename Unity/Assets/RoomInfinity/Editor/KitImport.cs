using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Import settings for the interface pictures: two pixels per layout unit, and corners that never stretch.
public sealed class KitImport:AssetPostprocessor {
 static readonly Dictionary<string,Vector4> corners=new Dictionary<string,Vector4>{
  {"Panel",Vector4.one*250},{"Border",Vector4.one*258},{"Plate",new Vector4(60,60,60,60)},{"Paper",Vector4.one*104},{"Frame",Vector4.one*102},
  {"Button",new Vector4(80,72,80,72)},{"ButtonMain",new Vector4(80,72,80,72)},{"ButtonGlow",new Vector4(80,72,80,72)},{"KeyCap",new Vector4(42,48,42,42)},{"Track",new Vector4(40,34,40,34)}};
 void OnPreprocessTexture(){
  if(!assetPath.Contains("/Resources/UI/"))return;
  var t=(TextureImporter)assetImporter;string name=Path.GetFileNameWithoutExtension(assetPath);
  t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;t.spritePixelsPerUnit=200;
  t.npotScale=TextureImporterNPOTScale.None;t.mipmapEnabled=name.StartsWith("Icon")||name.StartsWith("Pip")||name.StartsWith("Disc")||name=="KeyCap"||name=="Gem";t.alphaIsTransparency=true;t.wrapMode=TextureWrapMode.Clamp;
  t.maxTextureSize=2048;t.textureCompression=TextureImporterCompression.CompressedHQ;
  var s=new TextureImporterSettings();t.ReadTextureSettings(s);s.spriteMeshType=SpriteMeshType.FullRect;t.SetTextureSettings(s);
  if(corners.TryGetValue(name,out var c)){t.spriteBorder=c;t.textureCompression=TextureImporterCompression.Uncompressed;}
 }
}
