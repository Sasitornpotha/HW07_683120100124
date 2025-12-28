import math

class Circle:
    def __init__(self, radius):
        self._radius = radius

    @property
    def radius(self):
        return self._radius

    @radius.setter
    def radius(self, value):
        self._radius = value

    def area(self):
        return math.pi * self.radius ** 2

    def circleinfo(self):
        print("Circle")
        print(f"Radius = {self.radius}")
        print(f"Area   = {self.area():.2f}")
        print()


class Rectangle:
    def __init__(self, width, height):
        self._width = width
        self._height = height

    @property
    def width(self):
        return self._width

    @property
    def height(self):
        return self._height

    def area(self):
        return self.width * self.height

    def rectangleinfo(self):
        print("Rectangle")
        print(f"Width  = {self.width}")
        print(f"Height = {self.height}")
        print(f"Area   = {self.area():.2f}")
        print()


class Cylinder:
    def __init__(self, radius, length):
        self._radius = radius
        self._length = length

    @property
    def radius(self):
        return self._radius

    @property
    def length(self):
        return self._length

    def area(self):
        return 2 * math.pi * self.radius ** 2 + \
               2 * math.pi * self.radius * self.length

    def volume(self):
        return math.pi * self.radius ** 2 * self.length

    def cylinderinfo(self):
        print("Cylinder")
        print(f"Radius = {self.radius}")
        print(f"Length = {self.length}")
        print(f"Area   = {self.area():.2f}")
        print(f"Volume = {self.volume():.2f}")
        print()


# ==========================
c = Circle(5)
c.circleinfo()

r = Rectangle(4, 6)
r.rectangleinfo()

cy = Cylinder(3, 10)
cy.cylinderinfo()
