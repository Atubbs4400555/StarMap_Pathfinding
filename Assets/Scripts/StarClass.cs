using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class Star {
    //vars needed for movement
    float radius;
    float offset;
    int direction;
    float positionalVal;

    //the name of the star
    string name;

    //vars needed for war
    int atWar = 0;
    int recordedWar;

    //procedure to run when initialising star
    public void Creation(string pname) {
        //generate random radius, offset and direction
        radius = Random.Range(15f, 150f);
        offset = Random.Range(0f, 360f);
        direction = Random.Range(0,10);
        if (direction == 0) {
            direction = -1;
        }
        else {
            direction = 1;
        }
        name = pname;
    }

    //returns distance from centre
    public float GetRadius() {
        return radius;
    }

    //generates a new radius
    public void GenRad() {
        radius = Random.Range(15f, 150f);
    }

    //returns the name of the star
    public string GetName() {
        return name;
    }

    //returns the direction of movement
    public int GetDirection() {
        return direction;
    }

    //determines status of war
    public int IsAtWar() {
        //if there is a war
        if (atWar > 0) {
            //minus one from the war timer
            atWar--;
            //if the war is over
            if (atWar == 0) {
                //return war end flag
                return -1;
            }
            //if war is not over
            else {
                //return no change flag
                return 0;
            }
        }
        //if there is no war
        else {
            //there is a 1 in 100000 chance to start a war
            if (Random.Range(0, 10000) == 0) {
                //when a war is started set the time for the war vetween 10 and 1000 months
                atWar = Random.Range(10, 1000);
                //record length of war
                recordedWar = atWar;
                //return war started flag
                return 1;
            }
            //if war is not started
            else {
                //return no change flag
                return 0;
            }
        }
    }

    //returns the star's current war status
    public int GetAtWar() {
        return atWar;
    }

    //returns the amount of time at war when first at war
    public int GetRecordedWar() {
        return recordedWar;
    }

    //returns position at given time
    public Vector3 Move(float time) {
        positionalVal = (time / radius + offset);
        return new Vector3(radius * Mathf.Sin(positionalVal) * direction, 0, radius * Mathf.Cos(positionalVal));
    }
}
