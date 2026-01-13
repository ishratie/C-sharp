using System;
using System.Runtime.ExceptionServices;

class Node //class for Node
{
    public int data; 
    public Node left, right;

    public Node(int d) //setting for node with parameter d
    {
        this.data = d;
        left = null;
        right = null;

    }
    
}


class binaryTree //class for binary Tree which was showed in tehtävä
{
    public void PreOrder(Node node) //root -> left -> right
    {
        if (node == null) return;

        Console.WriteLine(node.data + " ");
        PreOrder(node.left);
        PreOrder(node.right);
    }
    public void InOrder(Node node)  // left → root → right
    {
        if (node == null) return;

        InOrder(node.left);
        Console.WriteLine(node.data + " ");
        InOrder(node.right);
    }

    public void PostOrder(Node node) // left → right → root
    {
        if (node == null) return;

        PostOrder(node.left);
        PostOrder(node.right);
        Console.WriteLine(node.data + " ");
    }
    public Node theRoot()
    {
        return firstNode;
    }

    // the tree 💀
    Node firstNode = new Node(25);
    Node secondNode = new Node(15);
    Node thirdNode = new Node(27);
    Node forthNode = new Node(12);
    Node thithNode = new Node(20);
    Node sixthNode = new Node(30);
    Node seventhNode = new Node(13);
    Node eighthNode = new Node(18);
    Node ninethNode = new Node(21);
    Node tenthNode = new Node(18);
    
    public binaryTree() {
        // the connecting a.k.a path n edges 💀
        firstNode.left = secondNode;
        firstNode.right = thirdNode;

        secondNode.left = forthNode;
        secondNode.right = thithNode;

        forthNode.right = seventhNode;

        thithNode.left = eighthNode;
        thithNode.right = ninethNode;

        thirdNode.right = sixthNode;
    }
}

class startthemachine //the main class to give output of program
{
    static void Main()
    {
        binaryTree tree = new binaryTree();
        Console.WriteLine("Preorder: ");
        tree.PreOrder(tree.theRoot());
        Console.WriteLine("------------");

        Console.WriteLine("Inorder: ");
        tree.InOrder(tree.theRoot());
        Console.WriteLine("------------");

        Console.WriteLine("PostOrder: ");
        tree.PostOrder(tree.theRoot());
        Console.WriteLine("------------");


    }
}