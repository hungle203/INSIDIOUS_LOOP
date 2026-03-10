using UnityEngine;

public class LavaDamage : MonoBehaviour
{
    [SerializeField] private int damagePerSecond = 30;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.TakeDamage(
                Mathf.RoundToInt(damagePerSecond * Time.deltaTime)
            );

            ToggleFire(other, true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ToggleFire(other, false);
        }
    }

    void ToggleFire(Collider player, bool state)
    {
        Transform fire = player.transform.Find("FireEffect");

        if (fire != null)
        {
            fire.gameObject.SetActive(state);
        }
    }
}