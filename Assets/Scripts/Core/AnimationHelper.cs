using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Core
{
    public class AnimationContext
    {
        public string eventName;
        public string strParam;
        public int intParam;
        public float floatParam;
        public Object objParam;
    }

    [RequireComponent(typeof(Animator))]
    public class AnimationHelper : MonoBehaviour
    {
        private Action<AnimationContext> callback;
        
        public void SetAction(Action<AnimationContext> callback)
        {
            this.callback = callback;
        }

        public void OnEventTrigger(AnimationEvent e)
        {
            var ctx = new AnimationContext()
            {
                eventName = e.functionName,
                strParam = e.stringParameter,
                intParam = e.intParameter,
                floatParam = e.floatParameter,
                objParam = e.objectReferenceParameter
            };    
            callback?.Invoke(ctx);
        }
    }
}