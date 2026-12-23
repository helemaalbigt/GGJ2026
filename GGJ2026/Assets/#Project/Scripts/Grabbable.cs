using UnityEngine;

public class Grabbable : MonoBehaviour
{
	public Rigidbody rigidBody;
	public GameObject mesh;
	public Renderer renderer;
	public AudioSource onCollisionSfx;

	[SerializeField] private float _moveableLinear;
	[SerializeField] private float _unmoveableLinear;

	[SerializeField] private float _moveableAngular;
	[SerializeField] private float _unmoveableAngular;

	private int _originalMeshLayer;

	public void SetHovered(bool hovered)
	{
		if (hovered)
		{
			_originalMeshLayer = mesh.layer;
			mesh.layer = LayerMask.NameToLayer("Outlined");
		}
		else
		{
			// the mesh can hold the colliders, so it has to stay on a layer in the grabbable mask
			mesh.layer = _originalMeshLayer;
		}
	}

	public Vector3 GetTopPos(float margin = 0f)
	{
		return renderer.bounds.center + (renderer.bounds.extents.y + margin) * Vector3.up;
	}

	public Vector3 GetBottomPos(float margin = 0f)
	{
		return renderer.bounds.center - (renderer.bounds.extents.y + margin) * Vector3.up;
	}

	public Vector3 GetBackPos(float margin = 0f)
	{
		return renderer.bounds.center - (renderer.bounds.extents.x + margin) * Vector3.up;
	}

	void OnCollisionEnter(Collision collision)
	{
		if (onCollisionSfx == null)
		{
			// play default sound at volume depending on collision force
			SfxManager.Instance.PlayOnCollisionSfx(Mathf.InverseLerp(0, 10f, collision.relativeVelocity.magnitude));
		}
		else
			// play custom assigned sound
			onCollisionSfx.Play();

	}

	public void SetMoveable(bool moveable)
	{
		rigidBody.linearDamping = moveable ? _moveableLinear : _unmoveableLinear;
		rigidBody.angularDamping = moveable ? _moveableAngular : _unmoveableAngular;
	}
}
