using System.Numerics;
using Raylib_cs;

public class VisionSense {
    public Kaneeth Kaneeth;
    public float VisionAngle = 90f;
    public float VisionDistance = 15f;
    public int VisionSegments = 24;

    public VisionSense( Kaneeth kaneeth ) {
        Kaneeth = kaneeth;
        Kaneeth.Attention = 50;
    }

    private bool InPanoramic( Vector3 target, out float panoramic, out float distance, out Vector3 direction ) {
        panoramic = 0;

        Vector3 origin  = Kaneeth.RigidBody.Position;
        Vector3 forward = Kaneeth.GetLookDirection();

        direction = target - origin;

        distance = direction.Length();

        if( distance > VisionDistance || distance == 0 ) return false;

        direction = Vector3.Normalize( direction );

        float dot = Vector3.Dot( forward, direction );

        float threshold = MathF.Cos( VisionAngle * 0.5f * ( MathF.PI / 180f ) );

        if( dot < threshold ) return false;

        panoramic = 1f - ( dot - threshold ) / ( 1f - threshold );

        return true;
    
    }

    private bool IsVisible( Vector3 target, int HashCode ) {
        
        bool HasLineOfSight = false;

        Vector3 from = Kaneeth.RigidBody.Position;
        Vector3 to   = ( target - from ) * VisionDistance;

        Game.Map.RayCastEntity<GenericEntity>( Kaneeth, from, to, e => {
            
            HasLineOfSight = e.GetHashCode() == HashCode;

        }, _ => HasLineOfSight = false );


        return HasLineOfSight;

    }

    public void Observe() {
               
        List<Vision>          seen      = new();
        List<PerifericVision> periferic = new();

        Game.Map.GetScene().ForEach( e => {
            
            if( !InPanoramic( 
                e.RigidBody.Position,
                out float panoramic,
                out float distance,
                out Vector3 direction
            ) ) return;

            if( !IsVisible( e.RigidBody.Position, e.GetHashCode() ) ) return;

            float t = Utils.CalculateStimulus( 
                Kaneeth.Attention,
                distance,
                panoramic,
                Kaneeth.Perceptron.Vision.VisionDistance
            );

            if( t > .4f ) {
                
                seen.Add( new() {
                    Target            = e,
                    PanoramicFactor   = panoramic,
                    Distance          = distance,
                    Direction         = direction,
                    LastViwedPosition = e.RigidBody.Position
                });
            
            } else {

                periferic.Add( new() {
                    Position = e.RigidBody.Position,
                    Relevance = 1
                });

            }

        });

        Kaneeth.Memory.Include( seen );
        Kaneeth.Memory.IncludeUnkown( periferic );

    }

    public void DebugVision() {

        Vector3 origin        = Kaneeth.RigidBody.Position;
        Vector3 forward       = Kaneeth.GetLookDirection();
        Vector3 referenceUp   = MathF.Abs( Vector3.Dot(forward, Vector3.UnitY)) > 0.999f? Vector3.UnitZ : Vector3.UnitY;
        Vector3 right         = Vector3.Normalize( Vector3.Cross(forward, referenceUp) );
        Vector3 up            = Vector3.Normalize( Vector3.Cross(right, forward) );
        Vector3 previousPoint = Vector3.Zero;

        float halfAngle = VisionAngle * 0.5f * ( MathF.PI / 180f );
        
        for( int i = 0; i <= VisionSegments; i++ ){
            
            float angle = (i / (float)VisionSegments) * MathF.Tau;

            Vector3 radial = right * MathF.Cos(angle) + up * MathF.Sin( angle );

            Vector3 direction = forward * MathF.Cos( halfAngle ) + radial * MathF.Sin( halfAngle );

            Vector3 point = origin + direction * VisionDistance;

            if( i > 0 ) Raylib.DrawLine3D( previousPoint, point, Color.Yellow );

            Raylib.DrawLine3D( origin, point, Color.Yellow );

            previousPoint = point;
            
        }

        Raylib.DrawLine3D(
            origin,
            origin + forward * VisionDistance,
            Color.Green
        );
        
        Vector3 to = Game.Map.Player.RigidBody.Position - origin;

        Raylib.DrawLine3D(
            origin,
            to,
            Color.Green
        );

    }


}