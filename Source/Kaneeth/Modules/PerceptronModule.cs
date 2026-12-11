using System.Numerics;

public class PerceptronModule {
    
    public VisionSense Vision;

    public PerceptronModule( Kaneeth kaneeth ) {
        
        Vision = new( kaneeth );

    }

    public List<Vision> Observe() {
        
        return Vision.Observe();
        
        // foreach( var vision in seen ) { }

    }


}