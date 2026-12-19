using System.Collections;
using CardGame.Cards;
using UnityEngine;

namespace CardGame.Combat
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class CombatSounds : MonoBehaviour
    {
        [System.Serializable]
        public class Cue
        {
            public AudioClip clip;
            [Range(0f, 1f)] public float volume;

            public Cue(float level) => volume = level;
        }

        [SerializeField] private Cue cutA = new Cue(1f);
        [SerializeField] private Cue cutB = new Cue(1f);
        [SerializeField] private Cue jab = new Cue(0.95f);
        [SerializeField] private Cue heavyCut = new Cue(0.93f);
        [SerializeField] private Cue cleave = new Cue(0.95f);
        [SerializeField] private Cue hurtA = new Cue(0.89f);
        [SerializeField] private Cue hurtB = new Cue(0.89f);
        [SerializeField] private Cue crush = new Cue(0.94f);
        [SerializeField] private Cue deflect = new Cue(0.93f);
        [SerializeField] private Cue thorns = new Cue(0.68f);
        [SerializeField] private Cue venom = new Cue(0.48f);
        [SerializeField] private Cue burst = new Cue(0.68f);
        [SerializeField, Range(0.07f, 0.25f)] private float hitSpacing = 0.12f;

        private bool _alternateCut;
        private bool _alternateHurt;
        private int _burstFrame = -1;

        public void PlayerAttack(CardData card, int hpLost, int hitIndex = 0)
        {
            if (!isActiveAndEnabled) return;
            Cue cue;
            if (hpLost == 0) cue = deflect;
            else if (card.cardType == CardType.AttackAll) cue = cleave;
            else if (card.id == "quick_jab") cue = jab;
            else if (card.id == "heavy_slash") cue = heavyCut;
            else
            {
                cue = _alternateCut ? cutB : cutA;
                _alternateCut = !_alternateCut;
            }

            // Card damage resolves in one frame. Space out only its audible contacts.
            if (hitIndex == 0) Play(cue);
            else StartCoroutine(DelayedHit(cue, hitIndex * hitSpacing));
        }

        private IEnumerator DelayedHit(Cue cue, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            Play(cue);
        }

        public void EnemyAttack(bool blocked, bool charged)
        {
            if (blocked) Play(deflect);
            else if (charged) Play(crush);
            else
            {
                Play(_alternateHurt ? hurtB : hurtA);
                _alternateHurt = !_alternateHurt;
            }
        }

        public void PoisonHit() => Play(venom);
        public void ThornsHit() => Play(thorns);

        public void Explosion()
        {
            // Several poisoned enemies can chain-explode during a single hit.
            if (_burstFrame == Time.frameCount) return;
            _burstFrame = Time.frameCount;
            Play(burst);
        }

        public void Play(Cue cue)
        {
            if (!isActiveAndEnabled || !cue.clip || cue.volume <= 0f) return;
            var source = GetComponent<AudioSource>();
            if (source.isActiveAndEnabled) source.PlayOneShot(cue.clip, cue.volume);
        }
    }
}
