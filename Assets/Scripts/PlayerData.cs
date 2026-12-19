
using System;

[Serializable]
public class PlayerTransformData
{
    public float positionX;
    public float positionY;

    public float rotationX;
    public float rotationY;

    public float scaleX;
    public float scaleY;
}

[Serializable]
public class PlayerData
{
    public string playerId;
    public string currentScene;

    public int lastCompletedLevel;
    public bool isGameCompleted;

    public PlayerTransformData transform;

    // true : le joueur reprend au point de départ de la scène
    // (nouvelle partie, ou scène corrigée par le serveur après une triche)
    public bool positionAuDepart;
}
