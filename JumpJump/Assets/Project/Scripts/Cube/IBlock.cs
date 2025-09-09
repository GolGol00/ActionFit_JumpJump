using UnityEngine;
using System;

public interface IBlock
{
    int Size { get; }                       
    Collider GetCollider { get; }           
    void OnReturnedToPool();               

}
