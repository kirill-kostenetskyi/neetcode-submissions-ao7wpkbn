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
    public TreeNode RemoveLeafNodes(TreeNode root, int target) {
        var res = DFS(root);
        if(res == true){
            return null;
        }
        return root;

        bool DFS(TreeNode root){
            if(root == null){
                return false;
            }
            var left = DFS(root.left);
            if(left){
                root.left = null;
            }
            var right = DFS(root.right);
            if(right){
                root.right= null;
            }

            if(root.left == null && root.right == null)
            {
                return root.val == target;
            }
            return false;
        } 
    }
}