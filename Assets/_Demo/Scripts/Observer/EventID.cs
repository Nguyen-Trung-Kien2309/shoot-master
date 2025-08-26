using System;
using System.Collections.Generic;
using UnityEngine;

public enum EventID
{
    None = 0,

    //UI
    ButtonJumpDown = 1000,
    ButtonJumpUp = 1001,

    //Game
    CreateMap = 5000,
    CreatePlayer,
    CreatePlayerWeapon,
    CountStartGame,

    HeroDied,
    EnemyDied,
    SkillChosen,
    StageFinish,
    WhishingStone,
    UpdateHeroExpUI,
    //Bullet hit
    HitTheEnemy,
    HitByTheEnemy
}