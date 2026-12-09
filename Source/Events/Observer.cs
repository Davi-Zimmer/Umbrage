public class Observer<T> {
    
    public Observer( Action[]? action = null ) {

        if( action != null ) {

            foreach( Callback a in Events ) {
                
                Add( a );

            }

        }

    }

    public delegate void Callback( T t );

    public List<Callback> Events = new();

    public void Trigger( T t ) { foreach( Callback a in Events ) a( t ); }

    public void Add( Callback action ) { Events.Add( action ); }

    public void Clear() { Events.Clear(); }

}


public class Observer : Observer<int> {
    
}