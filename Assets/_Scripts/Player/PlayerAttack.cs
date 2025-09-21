using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefaps;

    [SerializeField] private List<Transform> attackTransform = new();
    [SerializeField] private float shootRate = 0.5f;

    [SerializeField] private int attackStage = 1;
    private GameObject attackStageGO;

    private void Awake()
    {
        attackStageGO = transform.Find("AttackStage").gameObject;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TakeAttackTransformPos(attackStage);
        StartCoroutine(Shoot());
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void IncreaseStage()
    {
        attackStage++;
        if (attackStage > 4) attackStage = 4;
        TakeAttackTransformPos(attackStage);
    }

    private void TakeAttackTransformPos(int attackStage)
    {
        attackTransform.Clear();
        GameObject stage = attackStageGO.transform.Find("Stage" + attackStage).gameObject;
        foreach (Transform pos in stage.transform)
        {
            attackTransform.Add(pos);
        }
    }

    private IEnumerator Shoot()
    {
        while (true)
        {
            foreach (Transform pos in attackTransform)
            {
                Instantiate(bulletPrefaps, pos.position, Quaternion.identity);
            }

            yield return new WaitForSeconds(shootRate);
        }
    }
}
