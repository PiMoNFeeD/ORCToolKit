using ORCToolKit.FileTypes;
using System.Diagnostics;
using System.Collections;

namespace ORCToolKit
{
	internal class TreeViewTweaksEntryExplorer: TreeView
	{
		internal class TweaksTreeNodeComparer: IComparer, IComparer<TreeNode>
		{
			public Int32 Compare( object? x, object? y )
			{
				if ( x is not TreeNode || y is not TreeNode )
					return Comparer.Default.Compare( x, y );

				return CompareNodes( (TreeNode)x, (TreeNode)y );
			}

			public Int32 Compare( TreeNode? x, TreeNode? y )
			{
				if ( x == null || y == null )
					return Comparer.Default.Compare( x, y );

				return CompareNodes( x, y );
			}

			private Int32 CompareNodes( TreeNode node1, TreeNode node2 )
			{
				return node1.Text.CompareTo( node2.Text );
			}
		}

		public TreeViewTweaksEntryExplorer()
		{
			// lua tends to group settings of the same type together,
			// but tbin does not preserve that order, so try to
			// group them manually here
			TreeViewNodeSorter = new TweaksTreeNodeComparer();
		}

		public void LoadTweaksFile( TweaksFile file )
		{
			BeginUpdate();

			Nodes.Clear();

			// create an array of nodes, and then populate it all at once using AddRange instead of adding nodes one by one
			TreeNode[] tweakNodes = new TreeNode[file.TotalEntries];

			Int32 i = 0;
			foreach ( TweaksFile.TweakBool tweakBool in file.TweakBools )
				tweakNodes[i++] = CreateTweakNode( tweakBool );
			foreach ( TweaksFile.TweakInt tweakInt in file.TweakInts )
				tweakNodes[i++] = CreateTweakNode( tweakInt );
			foreach ( TweaksFile.TweakFloat tweakFloat in file.TweakFloats )
				tweakNodes[i++] = CreateTweakNode( tweakFloat );
			foreach ( TweaksFile.TweakFloatArray tweakFloatArray in file.TweakFloatArrays )
				tweakNodes[i++] = CreateTweakNode( tweakFloatArray );

			Nodes.AddRange( tweakNodes );

			EndUpdate();
		}

		public TreeNode CreateTweakNode( object tweak, TreeNodeCollection? insertTo = null )
		{
			TreeNode tweakNode = new TreeNode()
			{
				Text = tweak.ToString(),
				Tag = tweak
			};

			if ( insertTo != null )
				insertTo.Add( tweakNode );

			return tweakNode;
		}

		private TreeNode CreateValueNode( string name )
		{
			TreeNode newNode = new TreeNode()
			{
				Text = name,
				Tag = true
			};

			return newNode;
		}
	}
}
