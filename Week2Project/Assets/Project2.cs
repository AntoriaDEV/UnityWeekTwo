using UnityEngine;

public class Project2 : MonoBehaviour
{
    // Variable Initialization
    [SerializeField]
    string characterName = "";
    [SerializeField, Range(2,6)]
    int proficiencyBonus = 0;
    [SerializeField]
    bool finesseWeapon = false;
    [SerializeField, Range(-5,5)]
    int strength = 0;
    [SerializeField, Range(-5,5)]
    int dexterity = 0;
    int hitModifier = 0;
    int enemyStat = 0;
    int playerD20 = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Check if Strength or Dexterity is higher and check if finesse is true, set hit modifier in accordance
        if ((dexterity > strength) && (finesseWeapon == true))
        {
            hitModifier = dexterity + proficiencyBonus;
        }
        else
        {
            hitModifier = strength + proficiencyBonus;
        }

        //roll a random value for the enemy
        enemyStat = Random.Range(10,20);

        //Roll a D20 for player
        playerD20 = Random.Range(1,20);

        //check if hit modifier is positive/negative
        if (hitModifier > 0)
        {
            Debug.Log(characterName + "'s hit modifier is +" + hitModifier);
        }
        else
        {
            Debug.Log(characterName + "'s hit modifier is " + hitModifier);
        }

        //Print general information
        Debug.Log("Enemy AC is " + enemyStat);
        Debug.Log(characterName + " rolled a " + playerD20);

        //Print if enemy is hit or not
        if ((playerD20 + hitModifier) > enemyStat)
        {
            Debug.Log("Good hit!");
        }
        else
        {
            Debug.Log("You couldn't get through their armor!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
