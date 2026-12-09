
using System.Collections;
using UnityEngine;

public class MuzzleFlash : MonoBehaviour
{
    [Header("Particle Effects")]
    public ParticleSystem muzzleParticles;
    public ParticleSystem flameParticles;
    public ParticleSystem smokeParticles;

    [Header("Flash Light")]
    public Light muzzleLight;
    public float lightDuration = 0.045f;
    public float lightIntensity = 5f;

    private Coroutine lightCoroutine;

    void Start()
    {
        if (muzzleLight != null)
            muzzleLight.enabled = false;
    }

    public void PlayFlash()
    {
        PlayParticles(muzzleParticles);
        PlayParticles(flameParticles);
        PlayParticles(smokeParticles);

        if (lightCoroutine != null)
        {
            StopCoroutine(lightCoroutine);
        }

        if (muzzleLight != null)
        {
            lightCoroutine = StartCoroutine(FlashLight());
        }
    }

    void PlayParticles(ParticleSystem particles)
    {
        if (particles == null)
            return;

        particles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        particles.Play();
    }

    IEnumerator FlashLight()
    {
        muzzleLight.enabled = true;
        muzzleLight.intensity = lightIntensity;

        yield return new WaitForSeconds(lightDuration);

        muzzleLight.enabled = false;
        lightCoroutine = null;
    }
}
