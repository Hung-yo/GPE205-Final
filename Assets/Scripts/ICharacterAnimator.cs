using UnityEngine;

public interface ICharacterAnimator
{
    void SetMoveInput(Vector2 moveInput);
    void SetSprint(bool sprint);
}
