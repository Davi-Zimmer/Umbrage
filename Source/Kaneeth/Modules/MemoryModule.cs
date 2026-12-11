using System.Numerics;

public class MemoryModule {
    
    // episocidMemory
    // 

    private Dictionary<int, Memory> Memories = new();
    private List<PerifericVision> UnknownVision = new();
    
    public MemoryModule() {
        
    }

    public void Include( List<Vision> seen ) {

        foreach( var pv in seen ) {

            if( Memories.TryGetValue( pv.Target.ID, out _ ) ) continue;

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
        
        foreach( var m in Memories ) {
        
            foreach( var pv in periferic ) {
                
                if( Utils.Around( m.Value.VisionData.Target.RigidBody.Position, pv.Position, 1 ) ) {
                    
                    UnknownVision.Add( pv );

                }

            }

        }

    }

}

public struct Memory {
    public float Relevance;
    //public float Confidence;
    public Vision VisionData;

}