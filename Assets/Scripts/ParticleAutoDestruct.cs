using UnityEngine;
using System.Collections;

public class ParticleAutoDestruct : MonoBehaviour
{
    public bool OnlyDeactivate;
    public bool DetachFromParent;

    public bool ParticlePlaying{ get { return particleSystem != null ? particleSystem.IsAlive() : false; } }

    private Transform mainParent;
    private Vector3 mainPos;
    private Quaternion mainRot;
    private ParticleSystem particleSystem;

    private void Awake()
    {
        particleSystem = GetComponent<ParticleSystem>();
        mainParent = transform.parent;
        mainPos = transform.localPosition;
        mainRot = transform.localRotation;
    }
    void OnEnable()
	{
        if (DetachFromParent)
            transform.SetParent(null);
		StartCoroutine(CheckIfAlive());
	}
	
	private IEnumerator CheckIfAlive ()
	{
		while(true)
		{
			yield return new WaitForSeconds(0.5f);
			if(!particleSystem.IsAlive(true))
			{
                if (OnlyDeactivate)
                {
                    gameObject.SetActive(false);
                    if (DetachFromParent)
                    {
                        transform.SetParent(mainParent);
                        transform.localPosition = mainPos;
                        transform.localRotation = mainRot;
                    }
                }
                else
                    GameObject.Destroy(this.gameObject);
				break;
			}
		}
	}
}
