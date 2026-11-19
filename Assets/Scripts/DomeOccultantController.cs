using UnityEngine;

public class DomeOccultantController : MonoBehaviour
{
    private Vector3 _positionInitiale;

    private void Awake()
    {
        _positionInitiale = transform.localPosition;
    }

    public void SetDomeVisible(bool estVisible)
    {
        gameObject.SetActive(estVisible);
    }

    public void SetPositionX(float x)
    {
        Vector3 pos = transform.localPosition;
        pos.x = _positionInitiale.x + x;
        transform.localPosition = pos;
    }

    public void SetPositionY(float y)
    {
        Vector3 pos = transform.localPosition;
        pos.y = _positionInitiale.y + y;
        transform.localPosition = pos;
    }

    public void SetPositionZ(float z)
    {
        Vector3 pos = transform.localPosition;
        pos.z = _positionInitiale.z + z;
        transform.localPosition = pos;
    }

    public void ReinitialiserPosition()
    {
        transform.localPosition = _positionInitiale;
    }
}