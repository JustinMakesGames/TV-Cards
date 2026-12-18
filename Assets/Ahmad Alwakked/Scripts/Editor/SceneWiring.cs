// Hulpjes om verwijzingen en waarden in de [SerializeField]-velden van scripts te zetten (alleen in de editor).
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class SceneWiring
{
    static SerializedProperty Find(SerializedObject so, Object target, string field)
    {
        var p = so.FindProperty(field);
        if (p == null) Debug.LogError("Card Memory: veld '" + field + "' bestaat niet op " + target.GetType().Name);
        return p;
    }

    public static void Ref(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        var p = Find(so, target, field);
        if (p == null) return;
        p.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void Refs<T>(Object target, string field, IList<T> values) where T : Object
    {
        var so = new SerializedObject(target);
        var p = Find(so, target, field);
        if (p == null) return;
        p.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void Float(Object target, string field, float value)
    {
        var so = new SerializedObject(target);
        var p = Find(so, target, field);
        if (p == null) return;
        p.floatValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void Int(Object target, string field, int value)
    {
        var so = new SerializedObject(target);
        var p = Find(so, target, field);
        if (p == null) return;
        p.intValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void Bool(Object target, string field, bool value)
    {
        var so = new SerializedObject(target);
        var p = Find(so, target, field);
        if (p == null) return;
        p.boolValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Voor een enum: geef het nummer van de waarde.
    public static void Choice(Object target, string field, int enumIndex)
    {
        var so = new SerializedObject(target);
        var p = Find(so, target, field);
        if (p == null) return;
        p.enumValueIndex = enumIndex;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
