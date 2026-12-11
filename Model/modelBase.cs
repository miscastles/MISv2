using static MIS.clsFunction;
using System.Runtime.Serialization;

namespace MIS.Model
{
    public abstract class modelBase
    {
        protected modelBase()
        {
            SetNullStringsToEmpty(this);
        }

        [OnDeserialized]
        private void onDeserialized(StreamingContext context)
        {
            SetNullStringsToEmpty(this);
        }
    }
}