 using System.Collections.Generic;
using Core.Agent;
using Tools;

namespace Core.CardCore
{
    public class ActionEventContext
    {
        public BaseCharacter owner;
        public List<BaseCharacter> targets;
        public ActionContext ctx;
    }

    public class ActionContext
    {
        public int damage;
        public List<int> buffIds;
    }

    public struct ActionEvent
    {
        public List<ActionEventContext> ctx;
        public ActionEvent(List<ActionEventContext> ctx)
        {
            this.ctx = ctx;
        }

        static ActionEvent e;

        public static void Trigger(List<ActionEventContext> ctx)
        {
            e.ctx = ctx;
            MMEventManager.TriggerEvent(e);
        }
    }
}