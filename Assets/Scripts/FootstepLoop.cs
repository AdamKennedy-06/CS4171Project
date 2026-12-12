using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FootstepLoop : MonoBehaviour
{
    public AudioClip footstepLoop;
    [Range(0f, 1f)] public float volume = 0.4f;

    public float minSpeed = 0.5f;
    public float walkSpeed = 3f;
    public bool scalePitchWithSpeed = true;
    public float fadeSpeed = 6f;

    private AudioSource source;
    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        source = gameObject.AddComponent<AudioSource>();
        source.clip = footstepLoop;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0f;
    }

    private void Update()
    {
        if (footstepLoop == null) return;

        Vector3 v = controller.velocity;
        v.y = 0f;
        bool moving = v.magnitude > minSpeed;

        float target = moving ? volume : 0f;
        source.volume = Mathf.MoveTowards(source.volume, target, fadeSpeed * Time.deltaTime);

        if (moving && !source.isPlaying)
            source.Play();
        else if (!moving && source.isPlaying && source.volume <= 0.001f)
            source.Pause();

        if (scalePitchWithSpeed && moving)
            source.pitch = Mathf.Clamp(v.magnitude / walkSpeed, 0.8f, 1.5f);
    }

}
