/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public void ReorderList(ListNode head) {
        var slow = head;
        var fast = head;
        while(fast?.next != null){
            slow = slow.next;
            fast = fast?.next?.next;
        }

        var secondHalfBegin = slow.next;

        slow.next = null;

        var secondHead = Reverse(secondHalfBegin);
        var firstHead = head;

        var dummy = new ListNode();

        while(firstHead != null && secondHead != null){
            dummy.next = firstHead;
            dummy = dummy.next;
            firstHead = firstHead.next;

            dummy.next = secondHead;
            dummy = dummy.next;
            secondHead = secondHead.next;
        }

        if(firstHead == null){
            dummy.next = secondHead;
        } else {
            dummy.next = firstHead;
        }

        ListNode Reverse(ListNode head){
            ListNode current = head;
            ListNode prev = null;
            while(current != null){
                var savedNext = current.next;
                current.next = prev;

                prev = current;
                current = savedNext;
            }
            return prev;
        }
    }
}