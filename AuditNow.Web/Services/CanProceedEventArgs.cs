using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;

namespace Julia.Client
{
    public class CanProceedEventArgs : EventArgs
    {
        private readonly ConcurrentDictionary<ComponentBase, string> mObjectionList;

        public CanProceedEventArgs(string actionName)
        {
            mObjectionList = new ConcurrentDictionary<ComponentBase, string>();

            ActionName = actionName;
        }

        public string ActionName { get; }

        public bool HasObjections { get => !mObjectionList.IsEmpty; }

        public void RegisterObjection(ComponentBase component, string description)
        {
            if(!mObjectionList.TryAdd(component, description))
                throw new InvalidOperationException($"Objection to {ActionName} by {component.GetType().Name} Already Registered!");
        }

        public IEnumerable<string> GetObjections()
        {
            return mObjectionList.Values;
        }
    }
}
