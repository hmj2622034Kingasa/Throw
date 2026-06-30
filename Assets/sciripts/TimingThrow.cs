using UnityEngine;
using UnityEngine.UI;

public class TimingThrow : MonoBehaviour
{
    public Slider slider;

    public Rigidbody ironBall;

    public float basePower = 20f;

    public float meatBonus = 3f;

    float gaugeValue;

    bool right = true;

    bool thrown = false;

    void Update()
    {
        if (thrown) return;

        MoveGauge();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Throw();
        }
    }

    void MoveGauge()
    {
        if (right)
        {
            gaugeValue += Time.deltaTime;

            if (gaugeValue >= 1f)
            {
                gaugeValue = 1f;
                right = false;
            }
        }
        else
        {
            gaugeValue -= Time.deltaTime;

            if (gaugeValue <= 0f)
            {
                gaugeValue = 0f;
                right = true;
            }
        }

        slider.value = gaugeValue;
    }

    void Throw()
    {
        thrown = true;

        float multiplier;

        float centerDistance =
            Mathf.Abs(gaugeValue - 0.5f);

        if (centerDistance < 0.05f)
            multiplier = 2.0f;
        else if (centerDistance < 0.15f)
            multiplier = 1.5f;
        else if (centerDistance < 0.3f)
            multiplier = 1.2f;
        else
            multiplier = 0.8f;

        float power =
            (basePower +
            GameManager.Instance.meatCount * meatBonus)
            * multiplier;

        ironBall.AddForce(
            Vector3.forward * power,
            ForceMode.Impulse);
    }
}