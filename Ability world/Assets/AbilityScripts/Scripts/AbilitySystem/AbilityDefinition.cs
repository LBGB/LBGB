using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XNode;

[CreateAssetMenu]
public class AbilityDefinition : NodeGraph
{
	private AbilityRootNode _rootNode;

	private AbilityRootNode GetRootNode
	{
		get
		{
			if (_rootNode == null)
			{
				foreach (AbilityNodeBase node in nodes)
				{
					if (node is AbilityRootNode)
					{
						_rootNode = node as AbilityRootNode;
						break;
					}
				}
			}

			return _rootNode;
		}
	}

	public void UseAbility(AbilityController ac)
	{
		GetRootNode?.UseAbility(ac);
	}
}