using Raylib_cs;

public class Sky {
    
    public static Starfield Stars = new(); //new( 50000 );
    //public static NebulaField Nebulas = new();
    public static int Atmosphere = 0;
    public static void Setup() {
        Stars.Generate();
        //Nebulas.Generate();
    }

    public static void Update( float delta ) {
        //Stars.Update( Game.Map.Player.Camera );
        Stars  .Draw  ( Game.Map.Player.Camera, delta  );
        // Nebulas.Update( Game.Map.Player.Camera );

    }


}