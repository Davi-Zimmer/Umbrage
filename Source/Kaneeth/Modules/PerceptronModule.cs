using System.Numerics;

public class PerceptronModule {
    
    public VisionModule Vision;
    public PerceptronModule( Kaneeth kaneeth ) {
        
        Vision = new( kaneeth );

    }

    public void Observe() {
        
        List<PanoramicVision> seen = Vision.Observe();

        foreach( var s in seen ) {
            Console.WriteLine( s.Target.GetGameType() );
        }

    }


}