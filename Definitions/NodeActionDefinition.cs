using UnityEngine;

    public abstract class NodeActionDefinition : ScriptableObject
    {
        [Header("UI")]
        public string id = "action_id";
        public string displayName = "Action";

        [TextArea(2, 6)]
        public string description;

         public virtual bool IsVisible(in ActionContext context) => true;
        public virtual bool CanExecute(in ActionContext context) => true;
        public abstract void Execute(in ActionContext context);
    }
