using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class LearningCurve : MonoBehaviour
{
    private Transform camTransform;

    public GameObject directionLight;

   

    private Transform lightTransform;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
        camTransform = this.GetComponent<Transform>();
        Debug.Log(camTransform.localPosition);

        //directionLight = GameObject.Find("Directional Light");







       

        lightTransform = directionLight.GetComponent<Transform>();
       
        Debug.Log(lightTransform.localPosition);

        






        
        /* Character hero = new Character();

        hero.PrintStatsInfo();

        Character heroine = new Character("Agatha");
        heroine.PrintStatsInfo();

        Weapon huntingBow = new Weapon("Hunting Bow", 105);
      */
       /* Character hero = new Character();
      
        Character hero2 = hero;

        hero2.name = "Sir Krane the Brave";

        hero.PrintStatsInfo();
        hero2.PrintStatsInfo();

       


       // hero2.Reset();

        Weapon huntingBow = new Weapon("Hunting Bow", 105);
        Weapon warBow = huntingBow;
        warBow.name = "War Bow";
        warBow.damage = 155;

        Paladin knight = new Paladin("Sir Arthur", huntingBow);
        knight.PrintStatsInfo();

        huntingBow.PrintWeaponStats();
        warBow.PrintWeaponStats();
       */
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}

