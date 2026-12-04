using System.Numerics;
using System.Runtime.InteropServices;
using Raylib_cs;

// ta gerando desenhos maior que a mesh e eu to cansado de mexer nisso

public class Nebula {
    private Shader Shader;
    public Mesh Mesh;
    public Material Material = Raylib.LoadMaterialDefault();
    private Vector3 Direction;
    private bool initialized = false; 

    private int cameraPositionLoc;
    private int distanceLoc;
    private int timeLoc;
    private int cameraRightLoc;
    private int cameraUpLoc;
    private int directionLoc;
    private float distance = 1000f;

    // --------------------------------------------------------- \\
    private int seedLoc;
    private int shapeLoc;
    private int scaleLoc;
    private int warpLoc;
    private int thresholdLoc;

    private int colorALoc;
    private int colorBLoc;
    private int colorCLoc;

    private float Scale;
    private float Warp;
    private float Threshold;
    private Vector2 Seed;
    private Vector2 Shape;
    private Vector3 ColorA;
    private Vector3 ColorB;
    private Vector3 ColorC;
    
    private Random random = new Random();

    public Nebula() {
        
        Shader = Shaders.Get( Shaders.Name.Nebula );
        
        Material.Shader = Shader;
       
        Direction = RandomDirection();

        Randomize();

        GenerateMesh();
        
        ShaderLocationConfig();
        
    }

    private Vector3 RandomDirection() {
        float angle = (float)random.NextDouble() * MathF.Tau;
        float y = 0.25f + (float)random.NextDouble() * 0.75f;
        float horizontal = MathF.Sqrt(1.0f - y * y);

        return new Vector3(
            MathF.Cos(angle) * horizontal,
            y,
            MathF.Sin(angle) * horizontal
        );
    }

    public void Randomize() {


        Seed = new Vector2( 
            (float)random.NextDouble() * 1000f,
            (float)random.NextDouble() * 1000f
        );

        Shape = new Vector2(
            0.5f + (float)random.NextDouble() * 1.5f,
            0.5f + (float)random.NextDouble() * 1.5f
        );

        Scale     = 0.5f  + (float)random.NextDouble() * 2f;
        Warp      = 0.3f  + (float)random.NextDouble() * 1.2f;
        Threshold = 0.25f + (float)random.NextDouble() * 0.3f;



        Vector3[][] palettes = {
            new Vector3[]{
                new Vector3(0.12f, 0.12f, 0.65f),
                new Vector3(0.48f, 0.12f, 0.75f),
                new Vector3(0.95f, 0.22f, 0.55f)
            },

            new Vector3[]{
                new Vector3(0.02f, 0.35f, 0.65f),
                new Vector3(0.05f, 0.75f, 0.65f),
                new Vector3(0.65f, 0.85f, 0.25f)
            },

            new Vector3[]{
                new Vector3(0.45f, 0.08f, 0.08f),
                new Vector3(0.85f, 0.25f, 0.05f),
                new Vector3(1.0f, 0.75f, 0.25f)
            }
        };

        Vector3[] palette = palettes[random.Next(palettes.Length)];

        ColorA = palette[0];
        ColorB = palette[1];
        ColorC = palette[2];

    }

    private void ShaderLocationConfig() {
        seedLoc           = Raylib.GetShaderLocation( Shader, "seed"      );
        shapeLoc          = Raylib.GetShaderLocation( Shader, "shape"     );
        scaleLoc          = Raylib.GetShaderLocation( Shader, "scale"     );
        warpLoc           = Raylib.GetShaderLocation( Shader, "warp"      );
        thresholdLoc      = Raylib.GetShaderLocation( Shader, "threshold" );
        colorALoc         = Raylib.GetShaderLocation( Shader, "colorA"    );
        colorBLoc         = Raylib.GetShaderLocation( Shader, "colorB"    );
        colorCLoc         = Raylib.GetShaderLocation( Shader, "colorC"    );

        cameraRightLoc    = Raylib.GetShaderLocation( Shader, "cameraRight" );
        cameraUpLoc       = Raylib.GetShaderLocation( Shader, "cameraUp" );
        directionLoc      = Raylib.GetShaderLocation( Shader, "direction" );
        cameraPositionLoc = Raylib.GetShaderLocation( Shader, "cameraPosition" );
        distanceLoc       = Raylib.GetShaderLocation( Shader, "nebulaDistance" );
        timeLoc           = Raylib.GetShaderLocation( Shader, "time" );

    }

    private unsafe void GenerateMesh() {
        int vertexCount = 6;

        Mesh = new Mesh {
            VertexCount = vertexCount,
            TriangleCount = 2,

            Vertices  = (float*)NativeMemory.Alloc( ( nuint )(vertexCount * 3 * sizeof (float ) ) ),
            TexCoords = (float*)NativeMemory.Alloc( ( nuint )(vertexCount * 2 * sizeof (float ) ) ),
            Normals   = (float*)NativeMemory.Alloc( ( nuint )(vertexCount * 3 * sizeof (float ) ) ),
            Tangents  = (float*)NativeMemory.Alloc( ( nuint )(vertexCount * 4 * sizeof (float ) ) ),
            Colors    = (byte* )NativeMemory.Alloc( ( nuint )(vertexCount * 4 * sizeof (byte  ) ) ),

            Indices = null  
        };

        Vector3[] corners = [
            new(-1, -1, 0),
            new( 1, -1, 0),
            new( 1,  1, 0),

            new(-1, -1, 0),
            new( 1,  1, 0),
            new(-1,  1, 0)
        ];

        Vector2[] uvs = [
            new(0, 0),
            new(1, 0),
            new(1, 1),

            new(0, 0),
            new(1, 1),
            new(0, 1)
        ];

        Direction = Vector3.Normalize(Direction);

        float baseWidth = 35f;
        float baseHeight = 25f;

        float shapeFactor = MathF.Max(Shape.X, Shape.Y);

        float warpFactor = 1.0f + Warp;

        float width = baseWidth * shapeFactor * warpFactor;
        float height = baseHeight * shapeFactor * warpFactor;
        float rotation = 0.5f;

        // cor roxo.
        byte r = 100;
        byte g = 65;
        byte b = 200;
        byte a = 255;

        for (int i = 0; i < vertexCount; i++) {
            Vector3 corner = corners[i];

            Mesh.Vertices[i * 3] = corner.X;
            Mesh.Vertices[i * 3 + 1] = corner.Y;
            Mesh.Vertices[i * 3 + 2] = 0;

            Mesh.TexCoords[i * 2] = uvs[i].X;
            Mesh.TexCoords[i * 2 + 1] = uvs[i].Y;

            Mesh.Normals[i * 3] = Direction.X;
            Mesh.Normals[i * 3 + 1] = Direction.Y;
            Mesh.Normals[i * 3 + 2] = Direction.Z;

            Mesh.Tangents[i * 4] = width;
            Mesh.Tangents[i * 4 + 1] = height;
            Mesh.Tangents[i * 4 + 2] = rotation;
            Mesh.Tangents[i * 4 + 3] = 0;

            Mesh.Colors[i * 4] = r;
            Mesh.Colors[i * 4 + 1] = g;
            Mesh.Colors[i * 4 + 2] = b;
            Mesh.Colors[i * 4 + 3] = a;
        }

        Raylib.UploadMesh( ref Mesh, false );

        initialized = true;

    }


    public unsafe void Draw( Camera3D camera ) {

        if( !initialized ) return;
        Vector3 forward = Vector3.Normalize(camera.Target - camera.Position);
        Vector3 right = Vector3.Normalize(Vector3.Cross(forward, camera.Up));
        Vector3 up = Vector3.Normalize(Vector3.Cross(right, forward));

        Vector3 cameraPosition = camera.Position;

        Raylib.SetShaderValue(Shader, cameraPositionLoc, &cameraPosition, ShaderUniformDataType.Vec3);
        Raylib.SetShaderValue(Shader, cameraRightLoc, &right, ShaderUniformDataType.Vec3);
        Raylib.SetShaderValue(Shader, cameraUpLoc, &up, ShaderUniformDataType.Vec3);
        Raylib.SetShaderValue(Shader, directionLoc, Direction, ShaderUniformDataType.Vec3);

        Raylib.SetShaderValue( Shader, timeLoc, (float)Raylib.GetTime(), ShaderUniformDataType.Float );
        Raylib.SetShaderValue( Shader, distanceLoc, distance, ShaderUniformDataType.Float );

        Raylib.SetShaderValue(Shader, seedLoc, Seed, ShaderUniformDataType.Vec2);
        Raylib.SetShaderValue(Shader, shapeLoc, Shape, ShaderUniformDataType.Vec2);

        Raylib.SetShaderValue(Shader, scaleLoc, Scale, ShaderUniformDataType.Float);
        Raylib.SetShaderValue(Shader, warpLoc, Warp, ShaderUniformDataType.Float);
        Raylib.SetShaderValue(Shader, thresholdLoc, Threshold, ShaderUniformDataType.Float);

        Raylib.SetShaderValue(Shader, colorALoc, ColorA, ShaderUniformDataType.Vec3);
        Raylib.SetShaderValue(Shader, colorBLoc, ColorB, ShaderUniformDataType.Vec3);
        Raylib.SetShaderValue(Shader, colorCLoc, ColorC, ShaderUniformDataType.Vec3);


        Raylib.BeginBlendMode( BlendMode.Alpha );

        Raylib.DrawMesh(
            Mesh,
            Material,
            Matrix4x4.Identity
        );

        Raylib.EndBlendMode();

    }

}
