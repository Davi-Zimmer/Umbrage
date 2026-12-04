using System.Numerics;
using Raylib_cs;

public class NebulaField {
    
    private List<Nebula> Nebulas;
    private int NebulasCount = 1;

    public NebulaField() {
        Nebulas = new();
    }

    public void Generate() {
        for( int i = 0; i < NebulasCount; i++ ) {

            Nebulas.Add( new() );

        }

    }

    public void Update( Camera3D camera  ) {
        
        Tick();
        Draw( camera );

    }

    private void Tick() {
        
    }

    private void Draw( Camera3D camera ) {

        foreach( Nebula nebula in Nebulas ) nebula.Draw( camera );

    }



}