// VRConfig.cs - ScriptableObject éditable dans l'inspecteur Unity
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "VRConfig", menuName = "VR/Config")]
public class VRConfig : ScriptableObject
{
    public List<string> profiles;
    public List<string> sessions;
}