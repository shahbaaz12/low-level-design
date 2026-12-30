package _5_Producer_Consumer.Basics;

import java.util.ArrayList;
import java.util.List;

public class Store {
    private int maxSize;
    private List<Object> list;

    public Store(int maxSize) {
        this.maxSize = maxSize;
        this.list = new ArrayList<>();
    }

    public int getStoreSize() {
        return maxSize;
    }

    public List<Object> getItems() {
        return list;
    }

    public void addItem(Object item) {
        list.add(item);
        System.out.println("Added Item : " + list.size());
    }

    public void removeItem() {
        System.out.println("Removed Item" + list.size());
        list.remove(list.size() - 1);
    }
}
