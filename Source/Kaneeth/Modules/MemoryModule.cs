using System.Numerics;

public class MemoryModule {
    
    // episocidMemory
    // 

    private Dictionary<int, Memory> Memories = new();
    private List<PerifericVision> Uncertainty = new();
    
    public MemoryModule() {
        
    }

    public void Include( List<Vision> seen ) {

        foreach( var pv in seen ) {

            if( Memories.TryGetValue( pv.Target.ID, out Memory m ) ) {
                m.VisionData.LastViwedPosition = pv.Target.RigidBody.Position;
                continue;
            }

            Memory memory = new() {
                Relevance = .1f,
                VisionData = pv
            };

            Memories.Add(
                pv.Target.ID,
                memory
            );

        }

    }

    public void IncludeUnkown( List<PerifericVision> periferic ) {
        
        foreach( var p in periferic ) {
            
            bool hasNerbyMemory = Memories.Values.Any( m => Utils.Around(
                m.VisionData.LastViwedPosition,
                p.Position,
                1
            ) );

            bool alreadyUncertain = Uncertainty.Any( u => Utils.Around( u.Position, p.Position, 2 ) );

            if( !hasNerbyMemory && !alreadyUncertain ) Uncertainty.Add( p ); 

        }
    
    }

}

public struct Memory {
    public float Relevance;
    //public float Confidence;
    public Vision VisionData;

}