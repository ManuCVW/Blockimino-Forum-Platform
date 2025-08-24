/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution {
    public IList<int> RightSideView(TreeNode root) {
        //Lista para almacenar los valores de los nodos de la vista derecha
        var result = new List<int>();

        //Evitar caso de arbol nulo
        if (root == null){
            return result;
        }
        //Caso valido queue para el recorrido por niveles
        var queue = new Queue<TreeNode>(); 
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var size = queue.Count;
            bool isFirst = true;
            
            while (size > 0)
            {
                size--;
                var node = queue.Dequeue();
                
                if (isFirst)
                {
                    //Si es el primer nodo del nivel, se agrega a la lista
                    result.Add(node.val);
                    isFirst = false;
                }
                
                if (node.right != null)
                    queue.Enqueue(node.right);
                
                if (node.left != null)
                    queue.Enqueue(node.left);
            }
        }
        return result.ToArray();
    }
}