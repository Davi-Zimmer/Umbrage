
using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Raylib_cs;

public unsafe class Starfield : IDisposable
{
    private const int StarCount = 50000;
    private const float StarRadius = 1000f;
    private float MinStarSize = .5f;
    private float MaxStarSize = 3;

    private Mesh mesh;
    private Shader shader;
    private Material material;

    private int cameraPositionLoc;
    private int cameraRightLoc;
    private int cameraUpLoc;
    private int radiusLoc;
    private int timeLoc;

    private bool initialized;

    public void Generate() {
        if( initialized ) Dispose();

        const int verticesPerStar = 6;

        int vertexCount = StarCount * verticesPerStar;

        mesh = new Mesh {
            VertexCount = vertexCount,
            TriangleCount = StarCount * 2,

            Vertices  = (float*)NativeMemory.Alloc( ( nuint )( vertexCount * 3 ), ( nuint )sizeof( float ) ),
            TexCoords = (float*)NativeMemory.Alloc( ( nuint )( vertexCount * 2 ), ( nuint )sizeof( float ) ),
            Normals   = (float*)NativeMemory.Alloc( ( nuint )( vertexCount * 3 ), ( nuint )sizeof( float ) ),
            Tangents  = (float*)NativeMemory.Alloc( ( nuint )( vertexCount * 4 ), ( nuint )sizeof( float ) ),
            Colors    = (byte* )NativeMemory.Alloc( ( nuint )( vertexCount * 4 ), ( nuint )sizeof( byte  ) ),

            Indices = null
        };

        Random random = new();

        Vector3[] corners =[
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

        for (int i = 0; i < StarCount; i++) {
            float y     = (float)( random.NextDouble() * 2.0 - 1.0 );
            float angle = (float)( random.NextDouble() * Math.PI * 2.0 );

            float horizontal = MathF.Sqrt(1f - y * y);

            Vector3 direction = new( 
                horizontal * MathF.Cos(angle),
                y,
                horizontal * MathF.Sin(angle)
            );

            float size = MinStarSize + (float)random.NextDouble() * MaxStarSize;

            float phase = (float)random.NextDouble() * MathF.Tau;

            float brightness = 0.55f + (float)random.NextDouble() * 0.45f;

            // Cores predominantemente brancas e azuladas.
            byte r = (byte)random.Next(200, 256); // random.Next(205, 256);
            byte g = (byte)random.Next(200, 245); // random.Next(215, 256);
            byte b = (byte)random.Next(200, 256); // random.Next(230, 256);

            // Pequena chance de estrelas mais quentes.
            if( random.NextDouble() < 0.08 ) {
                r = 255;
                g = (byte)random.Next(190, 235);
                b = (byte)random.Next(150, 215);
            }

            int baseVertex = i * verticesPerStar;

            for( int j = 0; j < verticesPerStar; j++ ) {
                int vertex = baseVertex + j;

                // Posição local do quadrilátero.
                Vector3 corner = corners[j];

                mesh.Vertices[vertex * 3     ] = corner.X;
                mesh.Vertices[vertex * 3 + 1 ] = corner.Y;
                mesh.Vertices[vertex * 3 + 2 ] = corner.Z;

                // Coordenadas UV.
                mesh.TexCoords[vertex * 2     ] = uvs[j].X;
                mesh.TexCoords[vertex * 2 + 1 ] = uvs[j].Y;

                // Direção da estrela.
                mesh.Normals[vertex * 3     ] = direction.X;
                mesh.Normals[vertex * 3 + 1 ] = direction.Y;
                mesh.Normals[vertex * 3 + 2 ] = direction.Z;

                // Metadados enviados ao shader.
                mesh.Tangents[vertex * 4     ] = size;
                mesh.Tangents[vertex * 4 + 1 ] = phase;
                mesh.Tangents[vertex * 4 + 2 ] = brightness;
                mesh.Tangents[vertex * 4 + 3 ] = 0f;

                // Cor RGBA.
                mesh.Colors[vertex * 4     ] = r;
                mesh.Colors[vertex * 4 + 1 ] = g;
                mesh.Colors[vertex * 4 + 2 ] = b;
                mesh.Colors[vertex * 4 + 3 ] = 255;
            }
        }

        // Envia a geometria para a GPU.
        Raylib.UploadMesh( ref mesh, false);

        // Carrega os shaders.
        shader = Shaders.Get( Shaders.Name.Star );

        material = Raylib.LoadMaterialDefault();
        material.Shader = shader;

        // Cache das localizações dos uniforms.
        cameraPositionLoc = Raylib.GetShaderLocation(shader, "cameraPosition");
        cameraRightLoc    = Raylib.GetShaderLocation(shader, "cameraRight");
        cameraUpLoc       = Raylib.GetShaderLocation(shader, "cameraUp");
        radiusLoc         = Raylib.GetShaderLocation(shader, "starRadius");
        timeLoc           = Raylib.GetShaderLocation(shader, "time");
        initialized       = true;
    }

    public void Draw(Camera3D camera, float time) {
        
        if( !initialized ) return;

        Vector3 forward = Vector3.Normalize( camera.Target - camera.Position );

        Vector3 right = Vector3.Normalize( Vector3.Cross( forward, camera.Up ) );

        Vector3 up = Vector3.Normalize( Vector3.Cross( right, forward ) );

        // Atualiza somente quatro uniforms.
        Vector3 cameraPosition = camera.Position;

        Raylib.SetShaderValue( shader, cameraPositionLoc, &cameraPosition, ShaderUniformDataType.Vec3 );
        Raylib.SetShaderValue( shader, cameraRightLoc   , &right         , ShaderUniformDataType.Vec3 );
        Raylib.SetShaderValue( shader, cameraUpLoc      , &up            , ShaderUniformDataType.Vec3 );

        float radius = StarRadius;

        Raylib.SetShaderValue( shader, radiusLoc, &radius, ShaderUniformDataType.Float );

        Raylib.SetShaderValue( shader, timeLoc, &time, ShaderUniformDataType.Float );

        // Desenha a malha inteira.
        Raylib.BeginBlendMode( BlendMode.Additive );

        Raylib.DrawMesh( mesh, material, Matrix4x4.Identity );

        Raylib.EndBlendMode();
    }

    public void Dispose() {
        Raylib.UnloadMesh(mesh);
        Raylib.UnloadMaterial(material);

        mesh = default;
        shader = default;
        material = default;

        initialized = false;
    }

}
