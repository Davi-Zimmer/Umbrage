using Raylib_cs;

public class RenderTexture {
    public static Dictionary<Name, RenderTexture2D> RenderTextures = new();
    public static List<Action> Unloaders = new();

    public static void Load() {

        Add( Name.Null, Raylib.LoadRenderTexture( 5, 5 ) );

    }

    public delegate void UnloaderCallback( RenderTexture2D rt );
    public static void Add( Name name, RenderTexture2D rt, Action? unloaderCB = null ) {
        
        RenderTextures.Add( name, rt );

        if( unloaderCB == null ) return;

        Unloaders.Add( unloaderCB );

    }
    
    public static RenderTexture2D Get( Name name ) {
        
        return RenderTextures.TryGetValue( name, out _ ) ? RenderTextures[ name ] : RenderTextures[ Name.Null ];

    }

    public enum Name {
        Null,
        Shadow
    }

    public static void Unload() {
        foreach( var RT in RenderTextures ) Raylib.UnloadRenderTexture( RT.Value );
        foreach( var unloader in Unloaders ) unloader();
    }

    public static void CustomUnload( Action unloader ) {
        Unloaders.Add( unloader );
    }

}