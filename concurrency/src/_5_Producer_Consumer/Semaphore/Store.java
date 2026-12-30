package _5_Producer_Consumer.Semaphore;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.ConcurrentLinkedQueue;

public class Store {
    private int maxSize;
    private ConcurrentLinkedQueue<Object> items;

    public Store(int maxSize) {
        this.maxSize = maxSize;
        this.items = new ConcurrentLinkedQueue<>();
    }

    public int getStoreSize() {
        return maxSize;
    }

    public ConcurrentLinkedQueue<Object> getItems() {
        return items;
    }

    public void addItem(Object item){
        System.out.println("Item is produced : " + items.size());
        items.add(item);
    }

    public void removeItem(){
        System.out.println("Item is consumed : " + items.size());
        items.remove();
    }
}
