using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Core.Messaging
{
    /// <summary>A centralized event system for decoupled signal transmission between systems and modules.
    /// Allows any part of the code to subscribe to and publish events or messages.</summary>
    public class EventBus
    {
        public void Subscribe<T>(Action<T> handler)
        {

        }

        public void Publish<T>(T eventData)
        {

        }
    }
}
