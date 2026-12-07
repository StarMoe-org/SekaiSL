using CP;
using Sekai;
using Sekai.UI;
using UnityEngine;

public class UIComponentController : global::Sekai.SceneEntryPoint
{
	[global::UnityEngine.SerializeField]
	private global::Sekai.UI.ListView listView;

	[global::UnityEngine.SerializeField]
	private global::Sekai.UI.CustomButton createButton;

	[global::UnityEngine.SerializeField]
	private global::Sekai.UI.CustomButton getContentButton;

	[global::UnityEngine.SerializeField]
	private global::Sekai.UI.CustomButton setContentButton;

	[global::UnityEngine.SerializeField]
	private global::Sekai.UI.CustomButton createAndSetContentButton;

	[global::UnityEngine.SerializeField]
	private global::Sekai.UI.CustomButton getContentIndexButton;

	[global::UnityEngine.SerializeField]
	private global::Sekai.UI.CustomButton setContentIndexButton;

	[global::UnityEngine.SerializeField]
	private global::Sekai.UI.CustomButton createAndSetContentIndexButton;

	[global::UnityEngine.SerializeField]
	private global::Sekai.UI.CustomButton addDataButton;

	private global::UnityEngine.Vector2 contentPos = global::UnityEngine.Vector2.zero;

	private int contentFirstIndex;

	[global::UnityEngine.SerializeField]
	private int dataNum;

	[global::UnityEngine.SerializeField]
	private int addDataNum;

	protected override void Start()
	{
		global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Load("se_live_default", "se_live_default.acb");
		createButton.onClick.AddListener(() =>
		{
			listView.CreateViewItem(dataNum);
		});
		getContentButton.onClick.AddListener(() =>
		{
			contentPos = listView.GetContentPosition();
		});
		setContentButton.onClick.AddListener(() =>
		{
			listView.SetContentPosition(contentPos);
		});
		createAndSetContentButton.onClick.AddListener(() =>
		{
			listView.SetContentPosition(contentPos);
			listView.CreateViewItem(dataNum);
		});
		getContentIndexButton.onClick.AddListener(() =>
		{
			contentFirstIndex = listView.GetContentFirstIndex();
		});
		setContentIndexButton.onClick.AddListener(() =>
		{
			listView.SetContentFirstIndex(contentFirstIndex);
		});
		createAndSetContentIndexButton.onClick.AddListener(() =>
		{
			listView.SetContentFirstIndex(contentFirstIndex);
			listView.CreateViewItem(dataNum);
		});
		addDataButton.onClick.AddListener(() =>
		{
			listView.AddViewItem(addDataNum);
		});
	}
}
