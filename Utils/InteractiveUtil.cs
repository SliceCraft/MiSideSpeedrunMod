using System.Reflection;
using UnityEngine;

namespace SpeedrunMod.Utils;

internal static class InteractiveUtil
{
    private static readonly FieldInfo InteractiveFieldInfo = typeof(ObjectInteractive).GetField(
        "objectInteractive",
        BindingFlags.Instance | BindingFlags.NonPublic);

    internal static bool IsInteractive(Collider collider)
    {
        if (collider == null)
        {
            return false;
        }

        ObjectInteractive objectInteractive = collider.GetComponentInParent<ObjectInteractive>(true);
        if (objectInteractive != null && IsInteractive(collider, objectInteractive))
        {
            return true;
        }

        foreach (Component component in collider.gameObject.GetComponentsInParent<Component>(true))
        {
            if (component == null)
            {
                continue;
            }

            if (IsInteractiveType(component.GetType().Name))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsInteractive(Collider collider, ObjectInteractive objectInteractive)
    {
        if (collider.gameObject == objectInteractive.gameObject)
        {
            return true;
        }

        if (collider.transform.IsChildOf(objectInteractive.transform))
        {
            return true;
        }

        if (InteractiveFieldInfo?.GetValue(objectInteractive) is GameObject target && target != null)
        {
            if (collider.gameObject == target || collider.transform.IsChildOf(target.transform))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsInteractiveType(string typeName) => typeName switch
    {
        nameof(ObjectInteractive) => true,
        nameof(ItemInteractive) => true,
        nameof(ObjectInteractiveItemTake) => true,
        nameof(ObjectInteractiveGroup) => true,
        nameof(MakeManeken_Interactive) => true,
        nameof(Metroidvania_Interactive) => true,
        nameof(Location14_QuestInteractive) => true,
        _ => typeName.EndsWith("Interactive")
            && !typeName.StartsWith("Trigger_")
            && !typeName.Contains("CaseInfo"),
    };
}
