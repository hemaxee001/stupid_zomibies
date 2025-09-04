using DG.Tweening;
using UnityEngine;

public class DoTweenLecture : MonoBehaviour
{
    public void StartAnim()
    {
        transform.DOMove(new Vector3(5, 0, 0), 2)
            .SetEase(Ease.InCubic)
            .OnStepComplete(() =>
            {
                Debug.Log("Animation Complete");
                transform.DOScale(new Vector3(3, 3, 0), 1);
            });
        //transform.DOScale(new Vector3(3, 3, 0), 1);
        //transform.DOLocalRotateQuaternion(Quaternion.Euler(0, 0, 1), 2);
    }
}
