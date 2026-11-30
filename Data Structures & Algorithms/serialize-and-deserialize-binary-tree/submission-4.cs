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

public class Codec {

    // Encodes a tree to a single string.
    public string Serialize(TreeNode root) {
        var res = new List<string>();
        DFS(root);
        void DFS(TreeNode root){
            if(root == null){
                res.Add("null");
                return;
            }
            res.Add(root.val + "");
            DFS(root.left);
            DFS(root.right);
        }
        var resStr = string.Join(',', res);
        return resStr;
    }

    // Decodes your encoded data to tree.
    public TreeNode Deserialize(string data) {
        var res = data.Split(',').ToList();
        int i = 0;
        var head = DFS(ref i);
        return head;

        TreeNode DFS(ref int i){
            if(res[i] == "null"){
                return null;
            }
            var root = new TreeNode();
            root.val = int.Parse(res[i]);

            i = i + 1;
            var left = DFS(ref i);
            root.left = left;
            i = i + 1;
            var right = DFS(ref i);
            root.right = right;

            return root;
        }
    }
}
