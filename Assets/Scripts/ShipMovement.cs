using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    //the elapsed time of the lerp
    float elapsedTime;

    //set the position of the ship in real space
    public void move(Vector3 newPos) {
        transform.position = newPos;
    }

    //lerp over a frame and return whether or not the lerp is finished
    public bool Lerp(Vector3 start, Vector3 end, float time) {
        for (int i = 0; i < 2; i++) {
            if (elapsedTime < time) {
                move(new Vector3(lerp(start.x, end.x, elapsedTime / time), 0, lerp(start.z, end.z, elapsedTime / time)));
                elapsedTime += 0.5f;
            }
            else {
                return false;
            }
        }
        return true;
    }

    //find the position along the lerp
    static float lerp(float strtvl, float endvl, float t) {
        return (strtvl + (endvl - strtvl) * t);
    }
}
