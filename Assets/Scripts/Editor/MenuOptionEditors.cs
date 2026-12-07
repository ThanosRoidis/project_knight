using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

internal static class MenuEditorUtil
{
    /// <summary>Draws the serialized fields declared by subclasses of <paramref name="stopBefore"/>.</summary>
    public static void DrawDeclaredFields(SerializedObject so, Type target, Type stopBefore)
    {
        var levels = new List<List<string>>();
        for (var t = target; t != null && t != stopBefore; t = t.BaseType)
        {
            var names = new List<string>();
            foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (f.IsDefined(typeof(NonSerializedAttribute), true)) continue;
                if (f.IsPublic || f.IsDefined(typeof(SerializeField), true))
                    names.Add(f.Name);
            }
            levels.Insert(0, names);
        }

        EditorGUILayout.Space();
        so.Update();
        foreach (var level in levels)
            foreach (var name in level)
            {
                var property = so.FindProperty(name);
                if (property != null)
                    EditorGUILayout.PropertyField(property, true);
            }
        so.ApplyModifiedProperties();
    }
}

[CustomEditor(typeof(MenuSelectable), true)]
[CanEditMultipleObjects]
public class MenuSelectableEditor : SelectableEditor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        MenuEditorUtil.DrawDeclaredFields(serializedObject, target.GetType(), typeof(UnityEngine.UI.Selectable));
    }
}

[CustomEditor(typeof(MenuSlider), true)]
[CanEditMultipleObjects]
public class MenuSliderEditor : SliderEditor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        MenuEditorUtil.DrawDeclaredFields(serializedObject, target.GetType(), typeof(UnityEngine.UI.Slider));
    }
}

[CustomEditor(typeof(MenuToggle), true)]
[CanEditMultipleObjects]
public class MenuToggleEditor : ToggleEditor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        MenuEditorUtil.DrawDeclaredFields(serializedObject, target.GetType(), typeof(UnityEngine.UI.Toggle));
    }
}
