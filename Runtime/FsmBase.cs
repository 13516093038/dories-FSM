namespace Dories.Fsm.Runtime
{
    public class FsmBase
    {
        public virtual string FsmName => GetType().Name;
        
        public virtual bool IsDestroyed{get; set;}

        internal virtual void Shutdown()
        {
            
        }
    }
}