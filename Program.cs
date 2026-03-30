using System.Collections.Generic;

namespace Assignment_12._1
{
    //Definition for singly-linked list.
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;

        }
        public ListNode AddLast(int value)
        {
            var current = this;
            while (current.next != null)
                current = current.next;

            current.next = new ListNode(value);
            return this;

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----- Letter Construction -----");
            string ransomNote = "aa";
            string magazine = "aba";
            Console.WriteLine($"Ransom Note: {ransomNote}");
            Console.WriteLine($"Magazine: {magazine}");
            Console.Write($"Ransom Note can be constructed from Magazine: {LetterConstruction(ransomNote, magazine)}\n");

            Console.WriteLine("\n----- Palindrome -----");
            ListNode head = new ListNode(1);
            head.AddLast(2);
            head.AddLast(2);
            head.AddLast(1);

            Console.Write("head = [");
            for (ListNode current = head; current != null; current = current.next)
            {
                if (current.next == null)
                    Console.Write(current.val + "]");
                else
                    Console.Write(current.val + ", ");
            }
            Console.Write($"\nIs the singly-linked list palindrome: {Palindrome(head)}\n");

        }

        public static bool LetterConstruction(string ransomNote, string magazine)
        {
            int[] freq = new int[26];

            // count letters in magazine
            foreach (char c in magazine)
                freq[c - 'a']++;

            // use letters for ransomNote
            foreach (char c in ransomNote)
            {
                if (freq[c - 'a'] == 0)
                    return false;

                freq[c - 'a']--;
            }

            return true;
        }

        public static bool Palindrome(ListNode head)
        {
            if (head == null || head.next == null)
                return true;

            ListNode slow = head;
            ListNode fast = head;

            // find the middle
            while (fast != null && fast.next != null)
            {
                slow = slow.next;
                fast = fast.next.next;
            }

            // reverse the second half
            ListNode prev = null;
            ListNode curr = slow;

            while (curr != null)
            {
                ListNode next = curr.next;
                curr.next = prev;
                prev = curr;
                curr = next;
            }

            // make prev the head of second half
            ListNode p1 = head;
            ListNode p2 = prev;

            // compare both halves
            while (p2 != null)
            {
                if (p1.val != p2.val)
                    return false;

                p1 = p1.next;
                p2 = p2.next;
            }

            return true;
        }
    }
}
