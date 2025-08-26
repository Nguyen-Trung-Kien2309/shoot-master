using System.Collections.Generic;
using UnityEngine;

public class GameDataManager
{
    public static MapProfile map = new MapProfile();
    public static HeroProfile hero = new HeroProfile();
    public static GunProfile gun = new GunProfile();
    public static Dictionary<int, int> heroSkill = new Dictionary<int, int>();

}
