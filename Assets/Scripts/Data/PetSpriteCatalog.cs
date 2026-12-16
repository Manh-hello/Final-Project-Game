using UnityEngine;

[CreateAssetMenu(menuName = "Monster Wars/Pet Sprite Catalog")]
public sealed class PetSpriteCatalog : ScriptableObject
{
    public Sprite dragon;
    public Sprite wolf;
    public Sprite carnivorousPlant;

    public Sprite Get(string code)
    {
        if (string.IsNullOrEmpty(code)) return dragon;
        switch (code.Replace("_", "").Replace("-", "").ToLowerInvariant())
        {
            case "wolf": return wolf;
            case "carnivorousplant":
            case "plant": return carnivorousPlant;
            default: return dragon;
        }
    }
}
