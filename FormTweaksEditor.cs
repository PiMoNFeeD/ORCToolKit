using ORCToolKit.FileTypes;
using ORCToolKit.Search;
using System.ComponentModel;
using System.Diagnostics;

namespace ORCToolKit
{
	public partial class FormTweaksEditor: FormEditor
	{
		private TweaksFile _file = new TweaksFile();
		override protected IFileType? CurrentFile { get { return _file; } }
		override protected string FileOpenDialogFilter { get { return "Tweak Files(*.lua;*.tbin)|*.lua;*.tbin|LUA Files(*.lua)|*.lua|TBIN Files(*.tbin)|*.tbin"; } }
		override protected string FileSaveDialogFilter { get { return "TBIN Files(*.tbin)|*.tbin"; } }

		public FormTweaksEditor( FileType fileType = FileType.TweaksBinary )
		{
			InitializeComponent();
			LocalizeComponent();

			OnNewFile += FormTweaksEditor_OnNewFile;
			OnOpenFile += FormTweaksEditor_OnOpenFile;
			OnSaveFile += FormTweaksEditor_OnSaveFile;
			OnEntriesUpdated += FormTweaksEditor_OnEntriesUpdated;
			MenuStripItemEdit.DropDownOpening += MenuStripItemEdit_DropDownOpening;
		}

		public override LocalizedControl[] LocalizedControls
		{
			get
			{
				return [
					new LocalizedControl { Object = this, ObjectName = this.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemFile, ObjectName = MenuStripItemFile.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemFileNew, ObjectName = MenuStripItemFileNew.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemFileOpen, ObjectName = MenuStripItemFileOpen.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemFileSave, ObjectName = MenuStripItemFileSave.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemEdit, ObjectName = MenuStripItemEdit.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemEditInsertBoolEntry, ObjectName = MenuStripItemEditInsertBoolEntry.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemEditInsertIntEntry, ObjectName = MenuStripItemEditInsertIntEntry.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemEditInsertFloatEntry, ObjectName = MenuStripItemEditInsertFloatEntry.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemEditInsertFloatArrayEntry, ObjectName = MenuStripItemEditInsertFloatArrayEntry.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemEditRemoveEntry, ObjectName = MenuStripItemEditRemoveEntry.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemFileExit, ObjectName = MenuStripItemFileExit.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemEditSearch, ObjectName = MenuStripItemEditSearch.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemEditSearchForward, ObjectName = MenuStripItemEditSearchForward.Name, FieldName = "Text" },
					new LocalizedControl { Object = MenuStripItemEditSearchBackward, ObjectName = MenuStripItemEditSearchBackward.Name, FieldName = "Text" },
					new LocalizedControl { Object = EntryTreeViewContextMenuItemRemove, ObjectName = EntryTreeViewContextMenuItemRemove.Name, FieldName = "Text" },
				];
			}
		}

		private void FormTweaksEditor_OnNewFile( object? sender, EventArgs e )
		{
			EntryTreeView.Nodes.Clear();
			EntryPropertyGrid.SelectedObject = null;
		}

		private void FormTweaksEditor_OnOpenFile( object? sender, EventArgs e )
		{
			EntryTreeView.LoadTweaksFile( _file );
		}

		private void FormTweaksEditor_OnSaveFile( object? sender, EventArgs e )
		{
			MenuStripItemFileSave.Enabled = false;
		}

		private void FormTweaksEditor_OnEntriesUpdated( object? sender, EntriesUpdatedEventArgs e )
		{
			TreeNode selectedNode = EntryTreeView.SelectedNode;
			if ( selectedNode != null )
			{
				// in case the number of entries has changed, update the text of the select node
				selectedNode.Text = selectedNode.Tag.ToString();
			}

			MenuStripItemFileSave.Enabled = e.HasUnsavedEdits;
			MenuStripItemEditSearch.Enabled = (_file.TotalEntries > 0);
			MenuStripItemEditSearchForward.Enabled = (_file.TotalEntries > 0) && !string.IsNullOrEmpty( LastSearchString );
			MenuStripItemEditSearchBackward.Enabled = (_file.TotalEntries > 0) && !string.IsNullOrEmpty( LastSearchString );
			StatusStripEntriesLabel.Text = string.Format( Resources.ORCToolKit.NumberOfEntries, _file.TotalEntries );
		}

		private void MenuStripItemEdit_DropDownOpening( object? sender, EventArgs e )
		{
			MenuStripItemEditRemoveEntry.Enabled = (EntryTreeView.SelectedNode != null);
		}

		override protected bool TrySearch( SearchDirection direction, string searchString, bool wholeWord, bool caseSensitive )
		{
			MenuStripItemEditSearchForward.Enabled = true;
			MenuStripItemEditSearchBackward.Enabled = true;

			Int32 startingPoint = 0;
			Int32 increment = 1;
			switch ( direction )
			{
				case SearchDirection.Forward:
				{
					increment = 1;
					if ( EntryTreeView.SelectedNode != null )
						startingPoint = EntryTreeView.SelectedNode.Index + 1;
					else
						startingPoint = 0;
					break;
				}
				case SearchDirection.Backward:
				{
					increment = -1;
					if ( EntryTreeView.SelectedNode != null )
						startingPoint = EntryTreeView.SelectedNode.Index - 1;
					else
						startingPoint = EntryTreeView.Nodes.Count - 1;
					break;
				}
			}

			for ( Int32 i = startingPoint; i >= 0 && i < EntryTreeView.Nodes.Count; i += increment )
			{
				if ( StringSearch.Compare( EntryTreeView.Nodes[i].Text, searchString, wholeWord, caseSensitive ) )
				{
					EntryTreeView.SelectedNode = EntryTreeView.Nodes[i];
					return true;
				}
			}

			return false;
		}

		private void MenuStripItemFileNew_Click( object sender, EventArgs e )
		{
			NewFile();
		}

		private void MenuStripItemFileOpen_Click( object sender, EventArgs e )
		{
			InvokeOpenDialog();
		}

		private void MenuStripItemFileSave_Click( object sender, EventArgs e )
		{
			InvokeSaveDialog();
		}

		private void MenuStripItemFileExit_Click( object sender, EventArgs e )
		{
			Close();
		}

		private void MenuStripItemEditInsertBoolEntry_Click( object sender, EventArgs e )
		{
			TweaksFile.TweakBool tweakBool = new TweaksFile.TweakBool();
			_file.TweakBools.Add( tweakBool );
			EntryTreeView.SelectedNode = EntryTreeView.CreateTweakNode( tweakBool, EntryTreeView.Nodes );
		}

		private void MenuStripItemEditInsertIntEntry_Click( object sender, EventArgs e )
		{
			TweaksFile.TweakInt tweakInt = new TweaksFile.TweakInt();
			_file.TweakInts.Add( tweakInt );
			EntryTreeView.SelectedNode = EntryTreeView.CreateTweakNode( tweakInt, EntryTreeView.Nodes );
		}

		private void MenuStripItemEditInsertFloatEntry_Click( object sender, EventArgs e )
		{
			TweaksFile.TweakFloat tweakFloat = new TweaksFile.TweakFloat();
			_file.TweakFloats.Add( tweakFloat );
			EntryTreeView.SelectedNode = EntryTreeView.CreateTweakNode( tweakFloat, EntryTreeView.Nodes );
		}

		private void MenuStripItemEditInsertFloatArrayEntry_Click( object sender, EventArgs e )
		{
			TweaksFile.TweakFloatArray tweakFloatArray = new TweaksFile.TweakFloatArray();
			_file.TweakFloatArrays.Add( tweakFloatArray );
			EntryTreeView.SelectedNode = EntryTreeView.CreateTweakNode( tweakFloatArray, EntryTreeView.Nodes );
		}

		private void MenuStripItemEditRemoveEntry_Click( object sender, EventArgs e )
		{
			TreeNode selectedNode = EntryTreeView.SelectedNode;
			if ( selectedNode != null )
				RemoveTreeNode( selectedNode );
		}

		private void MenuStripItemEditSearch_Click( object sender, EventArgs e )
		{
			InvokeSearchDialog();
		}

		private void MenuStripItemEditSearchForward_Click( object sender, EventArgs e )
		{
			InvokeSearch( SearchDirection.Forward, LastSearchString, LastSearchWholeWord, LastSearchCaseSensitive );
		}

		private void MenuStripItemEditSearchBackward_Click( object sender, EventArgs e )
		{
			InvokeSearch( SearchDirection.Backward, LastSearchString, LastSearchWholeWord, LastSearchCaseSensitive );
		}

		private void EntryTreeView_AfterSelect( object sender, TreeViewEventArgs e )
		{
			EntryPropertyGrid.SelectedObject = e.Node.Tag;
		}

		private void EntryTreeView_NodeMouseClick( object sender, TreeNodeMouseClickEventArgs e )
		{
			TreeView entryView = (TreeView)sender;

			switch ( e.Button )
			{
				case MouseButtons.Right:
				{
					entryView.SelectedNode = e.Node;
					break;
				}
			}
		}

		private void EntryTreeViewContextMenu_Opening( object sender, CancelEventArgs e )
		{
			TreeNode selectedNode = EntryTreeView.SelectedNode;
			if ( selectedNode == null )
			{
				e.Cancel = true;
				return;
			}

			ContextMenuStrip contextMenu = (ContextMenuStrip)sender;
			contextMenu.Tag = selectedNode;
		}

		private void EntryTreeViewContextMenuItemRemove_Click( object sender, EventArgs e )
		{
			TreeNode selectedNode = (TreeNode)EntryTreeViewContextMenu.Tag;
			RemoveTreeNode( selectedNode );
		}

		private void EntryPropertyGrid_PropertyValueChanged( object sender, PropertyValueChangedEventArgs e )
		{
			if ( sender is not PropertyGrid )
				return;

			PropertyGrid entryPropertyGrid = (PropertyGrid)sender;
			entryPropertyGrid.Refresh();

			EntriesUpdated();
		}

		private void RemoveTreeNode( TreeNode nodeToRemove )
		{
			if ( nodeToRemove.Tag is true )
			{
				// this is a value of a float array, we need to remove that instead
				nodeToRemove = nodeToRemove.Parent;
			}

			bool success = false;
			if ( nodeToRemove.Tag is TweaksFile.TweakBool )
			{
				TweaksFile.TweakBool tweakBool = (TweaksFile.TweakBool)nodeToRemove.Tag;
				success = _file.TweakBools.Remove( tweakBool );
			}
			else if ( nodeToRemove.Tag is TweaksFile.TweakInt )
			{
				TweaksFile.TweakInt tweakInt = (TweaksFile.TweakInt)nodeToRemove.Tag;
				success = _file.TweakInts.Remove( tweakInt );
			}
			else if ( nodeToRemove.Tag is TweaksFile.TweakFloat )
			{
				TweaksFile.TweakFloat tweakFloat = (TweaksFile.TweakFloat)nodeToRemove.Tag;
				success = _file.TweakFloats.Remove( tweakFloat );
			}
			else if ( nodeToRemove.Tag is TweaksFile.TweakFloatArray )
			{
				TweaksFile.TweakFloatArray tweakFloatArray = (TweaksFile.TweakFloatArray)nodeToRemove.Tag;
				success = _file.TweakFloatArrays.Remove( tweakFloatArray );
			}
			else
			{
				// this cannot happen
				Debug.Assert( false );
			}

			Debug.Assert( success );
			nodeToRemove.Remove();
			EntriesUpdated();
		}
	}
}
