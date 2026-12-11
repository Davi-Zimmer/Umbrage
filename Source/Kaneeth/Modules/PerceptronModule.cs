using System.Numerics;

public class PerceptronModule {
    
    public VisionSense Vision;

    public PerceptronModule( Kaneeth kaneeth ) {
        
        Vision = new( kaneeth );

    }

    public void Observe() {
        
        Vision.Observe();
        
        // foreach( var vision in seen ) { }

    }


}