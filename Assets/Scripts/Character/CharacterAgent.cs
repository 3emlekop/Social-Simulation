using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
using Data;

namespace Entities
{
    public class CharacterAgent : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private float moveSpeed;

        public Vector2 Position => characterTransform.localPosition;

        private Coroutine currentMoveCoroutine;
        private Transform characterTransform;

        private void Awake()
        {
            characterTransform = transform;
        }

        public void Apply(CharacterData data)
        {
            // image.sprite = data.Sprite;
            // nameText.text = data.Name;
        }

        public void MoveTo(Vector2 position, Action callback = null)
        {
            if (currentMoveCoroutine != null)
            {
                StopCoroutine(currentMoveCoroutine);
            }
            currentMoveCoroutine = StartCoroutine(MoveCoroutine(position, callback));
        }

        private IEnumerator MoveCoroutine(Vector2 position, Action callback)
        {
            while (Vector2.Distance(characterTransform.localPosition, position) > 0.01f)
            {
                characterTransform.localPosition = Vector2.Lerp(characterTransform.localPosition, position, Time.deltaTime * moveSpeed);
                yield return null;
            }
            callback?.Invoke();
        }
    }
}